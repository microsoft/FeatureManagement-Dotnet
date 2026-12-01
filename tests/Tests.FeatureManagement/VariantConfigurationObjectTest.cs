// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
//
using Microsoft.FeatureManagement;
using System.Threading.Tasks;
using Xunit;

namespace Tests.FeatureManagement
{
    public class VariantConfigurationObjectTest
    {
        [Fact]
        public async Task CustomProviderPassesObjectToVariant()
        {
            var value = new object();
            var definition = new FeatureDefinition
            {
                Name = "Feature",
                Status = FeatureStatus.Disabled,
                Allocation = new Allocation { DefaultWhenDisabled = "Variant" },
                Variants = new[] { new VariantDefinition { Name = "Variant", ConfigurationObject = value } }
            };
            var manager = new FeatureManager(new InMemoryFeatureDefinitionProvider(new[] { definition }));

            Variant variant = await manager.GetVariantAsync("Feature");

            Assert.Same(value, variant.ConfigurationObject);
            Assert.Null(variant.Configuration);
        }
    }
}