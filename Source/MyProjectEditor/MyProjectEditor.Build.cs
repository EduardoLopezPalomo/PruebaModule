using UnrealBuildTool;

public class MyProjectEditor: ModuleRules
{
    public MyProjectEditor(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(new string[] {
            "Core",
            "CoreUObject",
            "Engine",
            "Slate",
            "SlateCore",
            "MyProject"
        });

        PrivateDependencyModuleNames.AddRange(new string[] {
            "UnrealEd", 
            "XmlParser", 
            "EditorStyle",
            "GraphEditor",
            "AppFramework",
            "MainFrame"
        });

        PublicIncludePaths.AddRange(new string[] {
            "MyProject",
            "MyProject/Variant_Strategy",
            "MyProject/Variant_TwinStick",
            "MyProject/Variant_TwinStick/AI"
        });

        // Uncomment if you are using Slate UI
        // PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

        // Uncomment if you are using online features
        // PrivateDependencyModuleNames.Add("OnlineSubsystem");

        // To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
    }
}
