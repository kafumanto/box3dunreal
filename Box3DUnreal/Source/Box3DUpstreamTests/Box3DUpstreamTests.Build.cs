using System;
using System.Diagnostics;
using System.IO;
using UnrealBuildTool;

public class Box3DUpstreamTests : ModuleRules
{
	public Box3DUpstreamTests(ReadOnlyTargetRules Target) : base(Target)
	{
		Type = ModuleType.External;

		if (Target.Platform != UnrealTargetPlatform.Win64 &&
			Target.Platform != UnrealTargetPlatform.Mac &&
			Target.Platform != UnrealTargetPlatform.Linux)
		{
			throw new BuildException("Box3D upstream tests are not supported on " + Target.Platform);
		}

		PublicDependencyModuleNames.Add("Box3DLibrary");

		string ThirdPartyPath = Path.GetFullPath(Path.Combine(ModuleDirectory, "..", "..", "ThirdParty"));
		string PlatformName = Target.Platform.ToString();
		string BuildDir = Path.Combine(ThirdPartyPath, "Intermediate", "UpstreamTests", PlatformName, "build");
		string InstallDir = Path.Combine(ThirdPartyPath, "Intermediate", "UpstreamTests", PlatformName, "install");
		string LibraryName = Target.Platform == UnrealTargetPlatform.Win64 ? "box3d_unreal_tests.lib" : "libbox3d_unreal_tests.a";
		string LibraryPath = Path.Combine(InstallDir, "lib", LibraryName);

		if (!File.Exists(LibraryPath))
		{
			BuildTests(ThirdPartyPath, BuildDir, InstallDir);
		}

		if (!File.Exists(LibraryPath))
		{
			throw new BuildException("Box3D upstream test build did not produce " + LibraryPath);
		}

		PublicIncludePaths.Add(Path.Combine(InstallDir, "include"));
		PublicAdditionalLibraries.Add(LibraryPath);
	}

	private void BuildTests(string SourceDir, string BuildDir, string InstallDir)
	{
		string CMake = FindCMake();
		Directory.CreateDirectory(BuildDir);

		Run(CMake, string.Format(
			"-S \"{0}\" -B \"{1}\" -DCMAKE_BUILD_TYPE=Release -DBUILD_SHARED_LIBS=OFF " +
			"-DBOX3D_DOUBLE_PRECISION=ON -DBOX3D_UNREAL_TESTS=ON -DCMAKE_INSTALL_PREFIX=\"{2}\"",
			SourceDir, BuildDir, InstallDir), SourceDir);
		Run(CMake, string.Format("--build \"{0}\" --config Release --target install", BuildDir), SourceDir);
	}

	private static void Run(string Executable, string Arguments, string WorkingDir)
	{
		ProcessStartInfo Info = new ProcessStartInfo(Executable, Arguments)
		{
			WorkingDirectory = WorkingDir,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
		};

		using (Process Proc = new Process())
		{
			Proc.StartInfo = Info;
			Proc.OutputDataReceived += (s, e) => { if (e.Data != null) Console.WriteLine("[box3d tests] " + e.Data); };
			Proc.ErrorDataReceived += (s, e) => { if (e.Data != null) Console.WriteLine("[box3d tests] " + e.Data); };
			Proc.Start();
			Proc.BeginOutputReadLine();
			Proc.BeginErrorReadLine();
			Proc.WaitForExit();
			if (Proc.ExitCode != 0)
			{
				throw new BuildException("Box3D upstream test CMake command failed with exit code {0}: {1}", Proc.ExitCode, Arguments);
			}
		}
	}

	private string FindCMake()
	{
		string Explicit = Environment.GetEnvironmentVariable("BOX3D_CMAKE");
		if (!string.IsNullOrWhiteSpace(Explicit) && File.Exists(Explicit.Trim().Trim('"')))
		{
			return Path.GetFullPath(Explicit.Trim().Trim('"'));
		}

		string[] EngineCandidates =
		{
			Path.Combine(EngineDirectory, "Extras", "ThirdPartyNotUE", "CMake", "bin", "cmake.exe"),
			Path.Combine(EngineDirectory, "Binaries", "ThirdParty", "CMake", "Win64", "bin", "cmake.exe"),
			Path.Combine(EngineDirectory, "Extras", "ThirdPartyNotUE", "CMake", "CMake.app", "Contents", "bin", "cmake"),
			Path.Combine(EngineDirectory, "Extras", "ThirdPartyNotUE", "CMake", "bin", "cmake"),
		};
		foreach (string Candidate in EngineCandidates)
		{
			if (File.Exists(Candidate)) return Candidate;
		}

		string PathValue = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
		foreach (string Dir in PathValue.Split(Path.PathSeparator))
		{
			foreach (string Name in new[] { "cmake.exe", "cmake" })
			{
				string Candidate = Path.Combine(Dir.Trim(), Name);
				if (File.Exists(Candidate)) return Candidate;
			}
		}

		throw new BuildException("Box3D upstream tests require CMake. Install it or set BOX3D_CMAKE.");
	}
}
