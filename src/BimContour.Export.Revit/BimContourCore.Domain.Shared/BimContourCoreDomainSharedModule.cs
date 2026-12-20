using System;
using BimContourCore.Storage.Shared;
using Volo.Abp.Modularity;

namespace BimContourCore.Domain.Shared;

[DependsOn(new Type[] { typeof(BimContourCoreStorageSharedModule) })]
internal class BimContourCoreDomainSharedModule : AbpModule
{
}
