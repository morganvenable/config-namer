# Onshape Configuration Namer

FeatureScript tools for automatically generating part names from configuration variable combinations.

## The Problem

When you have multiple configuration variables in Onshape (e.g., "Configuration" and "Offset"), you want to automatically create unique names for each combination:

| Configuration | Offset | Desired Name      |
|---------------|--------|-------------------|
| Up 29h        | 1.0    | Up 29h 1.0        |
| Up 29h        | 0.7    | Up 29h 0.7        |
| Up 26h        | 1.0    | Up 26h 1.0        |
| Up Asym 26h   | 0.7    | Up Asym L 26h 0.7 |

## Solution Overview

There are **two approaches** to solve this in Onshape:

### Approach 1: FeatureScript (This Repository)

Use the `ConfigNamer.fs` FeatureScript to automatically set part names based on configuration variables.

### Approach 2: Configured Text Variables (No FeatureScript Required)

A simpler approach using Onshape's built-in features:

1. Create a **text variable** in your Part Studio for each name component
2. **Configure** each text variable in the configuration table
3. Create a **formula-based text variable** that concatenates them
4. Use the concatenated variable as your part name

## Installation

1. Open your Onshape document
2. Create a new **Feature Studio** (click + → Feature Studio)
3. Copy the contents of `ConfigNamer.fs` into the Feature Studio
4. Click the checkmark to commit
5. The features will now be available in your Part Studio toolbar

## Features Included

### 1. Config Namer
The main feature for concatenating configuration values into a part name.

**Usage:**
1. Add the "Config Namer" feature to your Part Studio
2. Select the part(s) to name
3. Enter your **Base Name** - this should reference a configuration variable
4. Optionally append up to 3 additional values
5. Choose your separator (space, hyphen, underscore, etc.)

### 2. Config Namer (with Length)
Special version when one of your configuration values is a length measurement.

**Usage:**
1. Add "Config Namer (with Length)" to your Part Studio
2. Select parts and enter base name
3. The length value will be formatted with your chosen unit and decimal places

### 3. Simple Config Name
Minimal version - just takes a single string and sets it as the part name.

**Usage:**
1. Add "Simple Config Name" feature
2. Select parts
3. Enter the full name string (can reference configured text variables)

## Recommended Workflow

### For Your Use Case (Configuration + Offset → Name)

**Step 1: Set up Configuration Variables**
```
Configuration: List variable with values [Up 29h, Up 26h, Up Asym 26h, Up Asym 29h]
Offset: List variable with values [1.0, 0.7]
```

**Step 2: Create a Configured Text Variable for the Name**
```
ConfigName: Text variable, configure it to match Configuration values
OffsetText: Text variable, configure it to match Offset values (as strings)
```

**Step 3: Add Config Namer Feature**
1. Select your part
2. Base Name: Reference `#ConfigName` (your text variable)
3. Enable "Append value 1"
4. Value 1: Reference `#OffsetText`

**Step 4: The name updates automatically for each configuration!**

## Alternative: Pure Variable Approach (No FeatureScript)

If you prefer not to use FeatureScript:

1. **Create text variables** in your Part Studio:
   - `ConfigText` (text variable)
   - `OffsetText` (text variable)
   - `FullName` (text variable with formula: `#ConfigText + " " + #OffsetText`)

2. **Configure each variable** in the Configurations panel:
   - For each row, set `ConfigText` to "Up 29h", "Up 26h", etc.
   - For each row, set `OffsetText` to "1.0", "0.7", etc.

3. **Use `#FullName`** wherever you need the concatenated name

4. **Set part name** using a feature or the Configured Properties table:
   - In Configured Properties, add a "Name" column
   - Reference the `#FullName` variable in each row

## Important Notes

### Property Override Behavior
- FeatureScript properties are applied first (during regeneration)
- Properties from the Properties dialog override FeatureScript
- Configured Part Properties table overrides everything
- **If names aren't updating**: Right-click the part → Properties → "Reset part properties"

### Limitations
- Cannot directly read the configuration row name in FeatureScript
- If you've manually edited a part name, FeatureScript cannot override it
- Computed properties require Enterprise/Professional plans

## Troubleshooting

**Q: The part name isn't changing when I switch configurations**
A: Make sure you haven't manually edited the part name. Use "Reset part properties" in the part properties dialog.

**Q: I deleted the Configured Properties table but names still don't update**
A: The part may have cached properties. Reset them via the Properties dialog.

**Q: Can I use this for Part Number instead of Name?**
A: Yes! Change `PropertyType.NAME` to `PropertyType.PART_NUMBER` in the FeatureScript.

## Sources & References

- [Using Computed Part Properties in Onshape](https://www.onshape.com/en/resource-center/tech-tips/using-computed-part-properties-in-onshape)
- [Onshape Configurations Documentation](https://cad.onshape.com/help/Content/configurations.htm)
- [Configuration name as option for export rules](https://forum.onshape.com/discussion/26705/configuration-name-as-option-for-export-rules)
- [Can a Configuration change the name of a Part](https://forum.onshape.com/discussion/8695/can-a-configuration-change-the-name-of-a-part-based-on-the-selected-options)

## License

MIT - Feel free to use and modify for your Onshape projects.
