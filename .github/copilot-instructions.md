# GitHub Copilot Instructions for Amnabi's Flags (Continued)

## Mod Overview and Purpose

**Mod Name:** Amnabi's Flags (Continued)  
**Author:** Amnabi  
**PackageId:** Mlie.AmnabisFlags

**Description:**  
"Amnabi's Flags (Continued)" is an update to the original Amnabi's Flags mod for RimWorld. It introduces in-game editable flags, allowing players to create their own unique flags with endless possibilities and combinations. The mod includes features like pole-icons that fit the game's GUI, Russian translations, and compatibility with the VE Props system.

## Key Features and Systems

### In-Game Editable Flags
- Players can build flagpoles or banner belts.
- Select a settlement to represent or enter a custom ID.
- Design and create your own flags.

### Procedurally Generated Flags
- Planned feature for AI factions.

### Additional Patterns and Images
- More patterns and images will be added to fit on flags.

## Coding Patterns and Conventions

### C# Coding Patterns
- **Modding Best Practices:** Follow RimWorld's modding guidelines and best practices.
- **Consistent Naming:** Use clear and consistent naming conventions for classes, methods, and variables.
- **Modular Code:** Break down code into manageable modules and classes to improve readability and maintainability.

### XML Integration
- **Def Files:** Use XML definition files to define new game elements like apparel, buildings, and flags.
- **Harmony Patches:** Use Harmony patches to modify existing game behavior without directly editing the game's source code.

## XML Integration

### XML Def Files
- **ApparelDefs/ApparelBannerBelt.xml:** Defines the banner belt apparel.
- **BuildingDefs/ThingDefs_Buildings.xml:** Defines building-related elements.
- **FlagPatternDefs/FlagPatterns.xml:** Defines flag patterns.
- **RuleDefs/Rules_Flags.xml:** Defines flag-related rules.
- **Patches/FactionFlagPatchExample.xml:** Example patch for faction flags.

### XML Usage
- Ensure all XML files are correctly formatted and placed in the appropriate directories.
- Use the provided XML def files as templates for creating new elements.

## Harmony Patching

### Harmony Patches
- **Purpose:** Modify existing game behavior without altering the original game files.
- **Usage:** Use the Harmony library to patch methods and add new functionality.

### Example Patch
- **FactionFlagPatchExample.xml:** Demonstrates how to patch faction flags using Harmony.

### Best Practices
- **Avoid Conflicts:** Ensure patches do not conflict with other mods.
- **Testing:** Thoroughly test patches to ensure they work as intended.

## Suggestions for Copilot

### General Tips
- **Code Generation:** Use Copilot to generate code snippets and boilerplate code for new features.
- **Code Review:** Utilize Copilot to review and suggest improvements to existing code.
- **Debugging:** Assist in debugging by generating potential solutions for common issues.

### Specific Use Cases
- **XML Defs:** Use Copilot to generate XML def files for new game elements.
- **Harmony Patches:** Use Copilot to generate Harmony patches for modifying game behavior.

### Examples
- **Generating a New Flag Pattern:**
  xml
  <Amnabi.FlagPatternDef>
    <defName>MyNewPattern</defName>
    <label>My New Pattern</label>
    <description>A new pattern for flags.</description>
    <patternType>Custom</patternType>
    <patternData>
      <!-- Define your pattern data here -->
    </patternData>
  </Amnabi.FlagPatternDef>
  

- **Creating a Harmony Patch:**
  csharp
  using HarmonyLib;
  using Verse;

  namespace Amnabi
  {
      [HarmonyPatch(typeof(ThingWithComps), "PostMake")]
      public static class ThingWithComps_PostMake_Patch
      {
          public static void Postfix(ThingWithComps __instance)
          {
              // Your patch logic here
          }
      }
  }
  

By following these guidelines and utilizing GitHub Copilot effectively, you can enhance the development of "Amnabi's Flags (Continued)" and contribute to making an even more engaging modding experience in RimWorld.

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

