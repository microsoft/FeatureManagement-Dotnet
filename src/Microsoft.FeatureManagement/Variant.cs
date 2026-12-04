// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
//
using Microsoft.Extensions.Configuration;

namespace Microsoft.FeatureManagement
{
    /// <summary>
    /// A variant for a feature.
    /// </summary>
    public class Variant
    {
        /// <summary>
        /// The name of the variant.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The configuration of the variant.
        /// </summary>
        public IConfigurationSection Configuration { get; set; }

        /// <summary>
        /// An in-memory configuration object for the variant.
        /// </summary>
    /// <summary>
    /// The configuration of the variant.
    /// </summary>
    /// <remarks>
    /// This value comes from <see cref="VariantDefinition.ConfigurationValue"/>.
    /// It is set when the variant is defined by <see cref="ConfigurationFeatureDefinitionProvider"/> and has a <c>configuration_value</c>.
    /// </remarks>
    public IConfigurationSection Configuration { get; set; }

    /// <summary>
    /// The configuration of the variant, as an in-memory object.
    /// </summary>
    /// <remarks>
    /// This value is the same instance as <see cref="VariantDefinition.ConfigurationObject"/>.
    /// It is only set by custom <see cref="IFeatureDefinitionProvider"/> implementations.
    /// When feature flags are loaded by <see cref="ConfigurationFeatureDefinitionProvider"/>, this property is null;
    /// use <see cref="Configuration"/> instead.
    /// The feature manager does not convert between <see cref="Configuration"/> and <see cref="ConfigurationObject"/>.
    /// </remarks>
    public object ConfigurationObject { get; set; }
    }
}
