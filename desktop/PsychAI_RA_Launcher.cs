using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace PsychAIRA
{
    static class Program
    {
        private const string AppTitle = "PsychAI RA";
        private const string Host = "127.0.0.1";
        private const string Port = "8769";
        private const string ProfileName = "psychai_ra";
        private const string ServerUrl = "http://127.0.0.1:8769/?profile=psychai_ra";
        private const string HealthUrl = "http://127.0.0.1:8769/api/health";

        [STAThread]
        static void Main()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
                string profilePath = Path.Combine(appDir, "profile.json");

                if (!File.Exists(profilePath))
                {
                    MessageBox.Show(
                        "Profile configuration not found:\n" + profilePath + "\n\nPlease place PsychAI_RA.exe in the PsychAI RA root directory.",
                        AppTitle,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                Dictionary<string, string> localCfg = LoadLocalIni(Path.Combine(appDir, "launcher.local.ini"));
                string scientistDir = LocateScientistDir(appDir, localCfg);
                if (string.IsNullOrEmpty(scientistDir))
                {
                    MessageBox.Show(
                        "Cannot locate sibling `psychai_scientist\\backend\\server.py`.\n\n" +
                        "Please clone https://github.com/8n98324n/psychai_scientist alongside `psychai_ra`, " +
                        "or set PSYCHAI_SCIENTIST_DIR in launcher.local.ini / environment variables.",
                        AppTitle,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // Inherit optional settings (e.g. WSL_PYTHON, PSYCHAI_DATA_DIR) from psychai_scientist\launcher.local.ini
                Dictionary<string, string> scientistCfg = LoadLocalIni(Path.Combine(scientistDir, "launcher.local.ini"));
                foreach (var kv in scientistCfg)
                {
                    if (!localCfg.ContainsKey(kv.Key) || string.IsNullOrEmpty(localCfg[kv.Key]))
                    {
                        localCfg[kv.Key] = kv.Value;
                    }
                }

                string serverPy = Path.Combine(scientistDir, "backend", "server.py");

                if (!IsServerAlive())
                {
                    EnsureOllamaRunning();
                    if (!StartBackend(appDir, scientistDir, serverPy, profilePath, localCfg))
                    {
                        MessageBox.Show(
                            "Failed to start local Python backend.\n\nPlease ensure Python, Anaconda/Miniconda, or WSL Python is installed.",
                            AppTitle,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return;
                    }

                    bool ready = false;
                    for (int i = 0; i < 30; i++)
                    {
                        Thread.Sleep(400);
                        if (IsServerAlive())
                        {
                            ready = true;
                            break;
                        }
                    }

                    if (!ready)
                    {
                        MessageBox.Show(
                            "Backend server startup timed out. Please check log: " + Path.Combine(Path.GetTempPath(), "psychai_studio_boot.log"),
                            AppTitle,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }

                LaunchDesktopWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error launching PsychAI RA:\n" + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static string LocateScientistDir(string appDir, Dictionary<string, string> localCfg)
        {
            var candidates = new List<string>();
            if (localCfg.ContainsKey("PSYCHAI_SCIENTIST_DIR") && !string.IsNullOrEmpty(localCfg["PSYCHAI_SCIENTIST_DIR"]))
            {
                candidates.Add(localCfg["PSYCHAI_SCIENTIST_DIR"]);
            }
            string envDir = Environment.GetEnvironmentVariable("PSYCHAI_SCIENTIST_DIR");
            if (!string.IsNullOrEmpty(envDir))
            {
                candidates.Add(envDir.Trim().Trim('"'));
            }
            DirectoryInfo parent = Directory.GetParent(appDir);
            if (parent != null)
            {
                candidates.Add(Path.Combine(parent.FullName, "psychai_scientist"));
            }

            foreach (string cand in candidates)
            {
                try
                {
                    string serverPy = Path.Combine(cand, "backend", "server.py");
                    if (File.Exists(serverPy)) return Path.GetFullPath(cand);
                }
                catch { }
            }
            return "";
        }

        static Dictionary<string, string> LoadLocalIni(string iniPath)
        {
            var cfg = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(iniPath)) return cfg;
            try
            {
                foreach (string rawLine in File.ReadAllLines(iniPath))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#") || line.StartsWith(";")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim().Trim('"');
                    if (!string.IsNullOrEmpty(key)) cfg[key] = val;
                }
            }
            catch { }
            return cfg;
        }

        static bool IsServerAlive()
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(HealthUrl);
                req.Timeout = 800;
                req.Method = "GET";
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    return resp.StatusCode == HttpStatusCode.OK;
                }
            }
            catch
            {
                return false;
            }
        }

        static void EnsureOllamaRunning()
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:11434/api/tags");
                req.Timeout = 400;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    if (resp.StatusCode == HttpStatusCode.OK) return;
                }
            }
            catch { }

            string ollamaExe = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Programs\Ollama\ollama.exe"
            );
            if (File.Exists(ollamaExe))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = ollamaExe;
                    psi.Arguments = "serve";
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                    psi.EnvironmentVariables["OLLAMA_HOST"] = "0.0.0.0:11434";
                    Process.Start(psi);
                }
                catch { }
            }
        }

        static bool StartBackend(
            string appDir,
            string scientistDir,
            string serverPy,
            string profilePath,
            Dictionary<string, string> localCfg
        )
        {
            string dataDir = "";
            if (localCfg.ContainsKey("PSYCHAI_DATA_DIR") && !string.IsNullOrEmpty(localCfg["PSYCHAI_DATA_DIR"]))
                dataDir = localCfg["PSYCHAI_DATA_DIR"];
            else
                dataDir = Environment.GetEnvironmentVariable("PSYCHAI_DATA_DIR") ?? "";

            if (string.IsNullOrEmpty(dataDir))
                dataDir = scientistDir;

            string customWslPy = localCfg.ContainsKey("WSL_PYTHON") ? localCfg["WSL_PYTHON"] : "";

            var extraEnv = new Dictionary<string, string>
            {
                { "PSYCHAI_HOST", Host },
                { "PSYCHAI_PORT", Port },
                { "PSYCHAI_APP_PROFILE", ProfileName },
                { "PSYCHAI_PROFILE_FILE", profilePath },
                { "PSYCHAI_DATA_DIR", dataDir }
            };

            // Prefer WSL Python when available (supports full scientific stack)
            string wslServerPy = ToWslPath(serverPy);
            string wslProfilePath = ToWslPath(profilePath);
            if (!string.IsNullOrEmpty(wslServerPy) && !string.IsNullOrEmpty(wslProfilePath))
            {
                string wslExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wsl.exe");
                if (File.Exists(wslExe))
                {
                    string wslDataDir = ToWslPath(dataDir);
                    if (string.IsNullOrEmpty(wslDataDir)) wslDataDir = dataDir;

                    string envPrefix =
                        "export PSYCHAI_HOST=\"" + Host + "\"; " +
                        "export PSYCHAI_PORT=\"" + Port + "\"; " +
                        "export PSYCHAI_APP_PROFILE=\"" + ProfileName + "\"; " +
                        "export PSYCHAI_PROFILE_FILE=\"" + wslProfilePath + "\"; " +
                        "export PSYCHAI_DATA_DIR=\"" + wslDataDir + "\"; ";

                    string cmd = string.IsNullOrEmpty(customWslPy)
                        ? "bash -lc '" + envPrefix + "python3 \"" + wslServerPy + "\"'"
                        : "bash -lc '" + envPrefix + "if [ -x \"" + customWslPy + "\" ]; then \"" + customWslPy + "\" \"" + wslServerPy + "\"; else python3 \"" + wslServerPy + "\"; fi'";

                    if (TrySpawn(wslExe, cmd, scientistDir, extraEnv)) return true;
                }
            }

            string userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string[] winPyCandidates = new string[]
            {
                Path.Combine(appDir, "runtime", "python.exe"),
                Path.Combine(appDir, "python", "python.exe"),
                Path.Combine(scientistDir, "runtime", "python.exe"),
                Path.Combine(scientistDir, "python", "python.exe"),
                Path.Combine(userHome, "anaconda3", "python.exe"),
                Path.Combine(userHome, "miniconda3", "python.exe")
            };

            foreach (string py in winPyCandidates)
            {
                if (File.Exists(py))
                {
                    if (TrySpawn(py, "\"" + serverPy + "\"", scientistDir, extraEnv)) return true;
                }
            }

            string pyLauncher = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "py.exe");
            if (File.Exists(pyLauncher))
            {
                if (TrySpawn(pyLauncher, "-3 \"" + serverPy + "\"", scientistDir, extraEnv)) return true;
            }

            return false;
        }

        static string ToWslPath(string winPath)
        {
            if (string.IsNullOrEmpty(winPath) || winPath.Length < 3 || winPath[1] != ':') return "";
            char drive = char.ToLowerInvariant(winPath[0]);
            string rest = winPath.Substring(2).Replace('\\', '/');
            return "/mnt/" + drive + rest;
        }

        static bool TrySpawn(string exe, string args, string workDir, Dictionary<string, string> envVars)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = exe;
                psi.Arguments = args;
                psi.WorkingDirectory = workDir;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                foreach (var kv in envVars)
                {
                    if (!string.IsNullOrEmpty(kv.Value))
                    {
                        psi.EnvironmentVariables[kv.Key] = kv.Value;
                    }
                }
                Process.Start(psi);
                return true;
            }
            catch
            {
                return false;
            }
        }

        static void LaunchDesktopWindow()
        {
            string profileDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PsychAI_RA_Desktop"
            );
            string[] browserCandidates = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Google\Chrome\Application\chrome.exe")
            };

            foreach (string browser in browserCandidates)
            {
                if (File.Exists(browser))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = browser;
                    psi.Arguments = "--app=\"" + ServerUrl + "\" --window-size=1480,940 --disable-extensions --no-first-run --no-default-browser-check --user-data-dir=\"" + profileDir + "\"";
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                    return;
                }
            }

            Process.Start(new ProcessStartInfo(ServerUrl) { UseShellExecute = true });
        }
    }
}
