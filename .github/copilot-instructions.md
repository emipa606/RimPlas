# GitHub Copilot Instructions for RimPlas (Continued)

## Overview
RimPlas (Continued) is a RimWorld mod that adds a variety of synthetic materials and items, including plastics, synthetic textiles, injection molding machines, carbon synthetics, graphene electrical buildings, and advanced synthetic items. The mod focuses on balanced production processes for the synthesis of vanilla resources and integrates well with existing saves and other mods.

## Key Features and Systems

- **Injection Molding Machines**: Two production buildings used for producing synthetic items.
- **Biofuel Refinery**: Vanilla building utilized for producing certain materials.
- **Research Projects**: Multiple research projects available in dedicated tabs, with an option to adjust base project costs.
- **Bulk Recipes**: Some recipes with reduced work and resource usage.
- **Compatibility**: Works with various other mods, including VGP Garden, D9 Simple Concrete, Industrialisation, RF Concrete (Continued), RT Fuse, N7 Defences Expanded, Insulation, VFE - Production, and WD Simple concrete.
- **Multiplayer Support**: Native support (beta).
- **Expansion Mod**: RimPlas Ghost Gear - Ultra Tech.

## Coding Patterns and Conventions

- **Harmony Patching**: The mod extensively uses Harmony for patching vanilla and other mod functions.
- **XML Definitions**: XML files are used to define new buildings, items, and recipes.
- **C# Code**: C# files contain the logic for new building behaviors, gizmos, and utility functions.

## XML Integration

- **Building Definitions**: XML files define new buildings such as lights, graphene batteries, and furniture.
- **Item Definitions**: XML files define new items such as asphalt and advanced synthetic materials.
- **Recipe Definitions**: XML files define new recipes for producing the synthetic items.
- **Work Givers**: XML files define new work givers for the production processes.

## Harmony Patching

- **Postfix Patches**: Commonly used to modify the behavior of vanilla methods after they execute.
- **Prefix Patches**: Used to modify the behavior of vanilla methods before they execute.
- **Transpiler Patches**: Used to modify the IL code of vanilla methods.

## Suggestions for Copilot

### General Coding

1. **Follow Harmony Patching Patterns**: When writing new patches, follow the existing patterns in the HarmonyPatching.cs file.
2. **Use XML Definitions Correctly**: Ensure that XML definitions for new buildings, items, and recipes are correctly formatted and placed in the appropriate folders.
3. **Maintain Code Consistency**: Adhere to the coding patterns and conventions established in the existing C# files.

### XML Definitions

1. **Add New Buildings**: When adding new buildings, define them in the `Defs/Buildings` folder and ensure they have the correct XML structure.
2. **Add New Items**: When adding new items, define them in the `Defs/Items` folder and ensure they have the correct XML structure.
3. **Add New Recipes**: When adding new recipes, define them in the `Defs/Recipes` folder and ensure they have the correct XML structure.

### Harmony Patches

1. **Create Postfix Patches**: When creating new postfix patches, use the following template:
    csharp
    [HarmonyPatch(typeof(TargetClass), "MethodName")]
    [HarmonyPatch(new Type[] { typeof(paramType1), typeof(paramType2) })]
    public static class PatchName
    {
        public static void Postfix(ref returnType __result, paramType1 param1, paramType2 param2)
        {
            // Patch logic
        }
    }
    

2. **Create Prefix Patches**: When creating new prefix patches, use the following template:
    csharp
    [HarmonyPatch(typeof(TargetClass), "MethodName")]
    [HarmonyPatch(new Type[] { typeof(paramType1), typeof(paramType2) })]
    public static class PatchName
    {
        public static bool Prefix(ref returnType __result, paramType1 param1, paramType2 param2)
        {
            // Patch logic
            return true; // Continue execution of the original method
        }
    }
    

3. **Create Transpiler Patches**: When creating new transpiler patches, use the following template:
    csharp
    [HarmonyPatch(typeof(TargetClass), "MethodName")]
    [HarmonyPatch(new Type[] { typeof(paramType1), typeof(paramType2) })]
    public static class PatchName
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator ilGenerator)
        {
            // Patch logic
            return instructions;
        }
    }
    

### Best Practices

1. **Test Thoroughly**: Always test new patches and XML definitions thoroughly to ensure they work as expected.
2. **Documentation**: Document new code and XML definitions for future reference and for other developers.
3. **Community Feedback**: Use the Discord channel for error reporting and feedback to improve the mod.

## Additional Resources

- **PDF Documentation**: The RimPlas Notes PDF provides detailed information about the mod's features and functionalities.
- **GitHub Repository**: The mod's source code is hosted on GitHub, where you can find the latest updates and contribute to the project.

By following these guidelines and patterns, you can effectively contribute to the RimPlas (Continued) mod and help enhance its functionality.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

