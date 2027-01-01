# Managed Redis permissions, costs and limits

What Azure Managed Redis needs from Azure, what it costs, and what `Vifaa.ManagedRedis` leaves to other tools.

## Permissions and costs

Add the identity of the application as a Redis user: open the instance in the Azure portal, select **Authentication**, then **User or service principal**, and select the member. Microsoft Entra groups are not supported. A Redis user gets full access to all commands and keys by default. Azure can limit that with a [custom access string](https://learn.microsoft.com/azure/redis/configure-access-permissions), which is in preview. For local development, add your own user and run `az login`.

An access key also works, if access keys are enabled on the instance. It gives full access, so prefer the identity.

Azure Managed Redis is billed per minute from the creation of the instance until its deletion, however little it is used, and it cannot be paused. The price depends on the tier, the size and high availability. See [Azure Managed Redis pricing](https://azure.microsoft.com/pricing/details/managed-redis/).

Each size has a limit on client connections, so register one client for the whole application. Redis works best with small values; Microsoft calls 100 KB large.

## Not covered

| Feature | Why |
| --- | --- |
| Creating instances, databases and access policies | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.RedisEnterprise`. |
| Subscribing to channels | A long-lived connection; use `GetSubscriber()` on your `IConnectionMultiplexer`. |
| Streams, geospatial indexes, HyperLogLog and the RediSearch, RedisJSON, RedisBloom and RedisTimeSeries modules | Use the `IDatabase` of StackExchange.Redis, or NRedisStack for the modules, on the same connection. |
| Lua scripts and multi-key transactions | Keys of one transaction must share a hash slot in a clustered cache; use `IDatabase` directly where you control the keys. |
