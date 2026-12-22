// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
//
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Tests.FeatureManagement
{
    class BlockingConfigurationProvider : ConfigurationProvider
    {
        private string _keyToBlock;

        public BlockingConfigurationProvider(IDictionary<string, string> data)
        {
            Data = new Dictionary<string, string>(data, StringComparer.OrdinalIgnoreCase);
        }

        public ManualResetEventSlim ReadBlocked { get; } = new ManualResetEventSlim();

        public ManualResetEventSlim ResumeRead { get; } = new ManualResetEventSlim();

        //
        // The next read of the key gets the current value, then waits for ResumeRead before returning it.
        public void BlockNextRead(string key)
        {
            _keyToBlock = key;
        }

        public override bool TryGet(string key, out string value)
        {
            bool found = base.TryGet(key, out value);

            if (string.Equals(key, _keyToBlock, StringComparison.OrdinalIgnoreCase) &&
                Interlocked.Exchange(ref _keyToBlock, null) != null)
            {
                ReadBlocked.Set();

                ResumeRead.Wait();
            }

            return found;
        }
    }
}
