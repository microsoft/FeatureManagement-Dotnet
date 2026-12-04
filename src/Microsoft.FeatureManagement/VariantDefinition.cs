// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
//

using Microsoft.Extensions.Configuration;

namespace Microsoft.FeatureManagement
{
    /// <summary>
    /// The definition for a variant of a feature.
    /// </summary>
    public class VariantDefinition
    {
        /// <summary>
        /// The name of the variant.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The value of the configuration for this variant of the feature.
        /// </summary>
        public IConfigurationSection ConfigurationValue { get; set; }

        /// <summary>
        /// An in-memory configuration object for the variant.
        /// </summary>
        /// <remarks>
        /// This property is for custom <see cref="IFeatureDefinitionProvider"/> implementations that do not read feature flags from <see cref="IConfiguration"/>. 
        /// These providers can set this property directly instead of building an <see cref="IConfigurationSection"/> for <see cref="ConfigurationValue"/>.
        /// <see cref="ConfigurationFeatureDefinitionProvider"/> does not set this property.
        /// </remarks>
        public object ConfigurationObject { get; set; }

        /// <summary>
        /// Overrides the state of the feature if this variant has been assigned.
        /// </summary>
        public StatusOverride StatusOverride { get; set; } = StatusOverride.None;
    }
}
