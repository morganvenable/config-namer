FeatureScript 2411;
import(path : "onshape/std/common.fs", version : "2411.0");

/**
 * ConfigNamer - Automatic Configuration Name Generator
 *
 * This FeatureScript creates unique part names by concatenating configuration
 * variable values. Use this when you have multiple configuration variables
 * (like "Configuration" and "Offset") and want to automatically generate
 * names like "Up 29h 1.0" for each configuration combination.
 *
 * USAGE:
 * 1. Create your configuration variables in the Configurations panel
 * 2. Add this feature to your Part Studio
 * 3. Select the part(s) to name
 * 4. Enter text fields that reference your configuration variables
 * 5. The part name will update automatically for each configuration
 *
 * IMPORTANT: If you've manually edited part names, use "Reset part properties"
 * in the part properties dialog before this feature will work.
 */

// ============================================================================
// FEATURE: Config Namer
// Sets part name based on concatenated configuration values
// ============================================================================

annotation { "Feature Type Name" : "Config Namer", "Feature Name Template" : "Name: #name" }
export const configNamer = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Parts to name",
                     "Filter" : EntityType.BODY && BodyType.SOLID }
        definition.parts is Query;

        annotation { "Name" : "Base Name (e.g., config variable)",
                     "Default" : "" }
        definition.baseName is string;

        annotation { "Name" : "Include separator" }
        definition.useSeparator is boolean;

        if (definition.useSeparator)
        {
            annotation { "Name" : "Separator", "Default" : " " }
            definition.separator is string;
        }

        annotation { "Name" : "Append value 1" }
        definition.useValue1 is boolean;

        if (definition.useValue1)
        {
            annotation { "Name" : "Value 1 (e.g., offset)", "Default" : "" }
            definition.value1 is string;
        }

        annotation { "Name" : "Append value 2" }
        definition.useValue2 is boolean;

        if (definition.useValue2)
        {
            annotation { "Name" : "Value 2", "Default" : "" }
            definition.value2 is string;
        }

        annotation { "Name" : "Append value 3" }
        definition.useValue3 is boolean;

        if (definition.useValue3)
        {
            annotation { "Name" : "Value 3", "Default" : "" }
            definition.value3 is string;
        }
    }
    {
        // Build the concatenated name
        var separator = definition.useSeparator ? definition.separator : " ";
        var name = definition.baseName;

        if (definition.useValue1 && definition.value1 != "")
        {
            name = name ~ separator ~ definition.value1;
        }

        if (definition.useValue2 && definition.value2 != "")
        {
            name = name ~ separator ~ definition.value2;
        }

        if (definition.useValue3 && definition.value3 != "")
        {
            name = name ~ separator ~ definition.value3;
        }

        // Get all selected parts
        const parts = evaluateQuery(context, definition.parts);

        if (size(parts) == 0)
        {
            throw regenError(ErrorStringEnum.CANNOT_RESOLVE_ENTITIES, ["parts"]);
        }

        // Set the name on each selected part
        for (var part in parts)
        {
            setProperty(context, {
                    "entities" : part,
                    "propertyType" : PropertyType.NAME,
                    "value" : name
                });
        }
    });


// ============================================================================
// FEATURE: Config Namer with Length
// For when one of your configuration values is a length measurement
// ============================================================================

annotation { "Feature Type Name" : "Config Namer (with Length)",
             "Feature Name Template" : "Name: #baseName #lengthValue" }
export const configNamerWithLength = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Parts to name",
                     "Filter" : EntityType.BODY && BodyType.SOLID }
        definition.parts is Query;

        annotation { "Name" : "Base Name", "Default" : "" }
        definition.baseName is string;

        annotation { "Name" : "Length Value" }
        isLength(definition.lengthValue, LENGTH_BOUNDS);

        annotation { "Name" : "Length Unit" }
        definition.lengthUnit is LengthUnit;

        annotation { "Name" : "Decimal Places", "Default" : 1 }
        isInteger(definition.decimalPlaces, { (unitless) : [0, 1, 4] } as IntegerBoundSpec);

        annotation { "Name" : "Append additional text" }
        definition.useAdditional is boolean;

        if (definition.useAdditional)
        {
            annotation { "Name" : "Additional text", "Default" : "" }
            definition.additionalText is string;
        }
    }
    {
        // Convert length to the specified unit
        var lengthInUnit = 0;
        var unitSuffix = "";

        if (definition.lengthUnit == LengthUnit.INCH)
        {
            lengthInUnit = definition.lengthValue / inch;
            unitSuffix = "in";
        }
        else if (definition.lengthUnit == LengthUnit.MILLIMETER)
        {
            lengthInUnit = definition.lengthValue / millimeter;
            unitSuffix = "mm";
        }
        else if (definition.lengthUnit == LengthUnit.CENTIMETER)
        {
            lengthInUnit = definition.lengthValue / centimeter;
            unitSuffix = "cm";
        }
        else if (definition.lengthUnit == LengthUnit.METER)
        {
            lengthInUnit = definition.lengthValue / meter;
            unitSuffix = "m";
        }
        else if (definition.lengthUnit == LengthUnit.FOOT)
        {
            lengthInUnit = definition.lengthValue / foot;
            unitSuffix = "ft";
        }

        // Round to specified decimal places
        var multiplier = pow(10, definition.decimalPlaces);
        var roundedValue = round(lengthInUnit * multiplier) / multiplier;

        // Build the name
        var name = definition.baseName ~ " " ~ toString(roundedValue);

        if (definition.useAdditional && definition.additionalText != "")
        {
            name = name ~ " " ~ definition.additionalText;
        }

        // Get all selected parts
        const parts = evaluateQuery(context, definition.parts);

        if (size(parts) == 0)
        {
            throw regenError(ErrorStringEnum.CANNOT_RESOLVE_ENTITIES, ["parts"]);
        }

        // Set the name on each selected part
        for (var part in parts)
        {
            setProperty(context, {
                    "entities" : part,
                    "propertyType" : PropertyType.NAME,
                    "value" : name
                });
        }
    });

// Length unit enum for the feature
export enum LengthUnit
{
    annotation { "Name" : "Inches" }
    INCH,
    annotation { "Name" : "Millimeters" }
    MILLIMETER,
    annotation { "Name" : "Centimeters" }
    CENTIMETER,
    annotation { "Name" : "Meters" }
    METER,
    annotation { "Name" : "Feet" }
    FOOT
}


// ============================================================================
// FEATURE: Simple Config Name
// Minimal version - just concatenates configuration text variables
// ============================================================================

annotation { "Feature Type Name" : "Simple Config Name" }
export const simpleConfigName = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Parts",
                     "Filter" : EntityType.BODY && BodyType.SOLID }
        definition.parts is Query;

        annotation { "Name" : "Full Name String", "Default" : "" }
        definition.fullName is string;
    }
    {
        const parts = evaluateQuery(context, definition.parts);

        if (size(parts) == 0)
        {
            throw regenError(ErrorStringEnum.CANNOT_RESOLVE_ENTITIES, ["parts"]);
        }

        for (var part in parts)
        {
            setProperty(context, {
                    "entities" : part,
                    "propertyType" : PropertyType.NAME,
                    "value" : definition.fullName
                });
        }
    });


// ============================================================================
// COMPUTED PROPERTY: Auto Config Name
// Use this as a computed part property that auto-generates names
// ============================================================================

/**
 * To use this computed property:
 * 1. Go to your Company/Enterprise settings
 * 2. Create a custom property of type "String"
 * 3. Set its "Computed property function" to this Feature Studio
 * 4. Select "autoConfigName" as the function
 * 5. The property will automatically show the concatenated config name
 *
 * Note: This requires Enterprise/Professional plan for custom computed properties
 */
export const autoConfigName = defineComputedPartProperty(function(context is Context, part is Query, definition is map)
    {
        // This computed property will show "Configuration Name"
        // You would customize this based on your specific configuration variables
        // Since we can't directly access config variable names, this serves as a template
        return "Auto-generated name - customize in Feature Studio";
    });
