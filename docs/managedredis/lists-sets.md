# Lists, sets and sorted sets

A list keeps items in order, a set keeps distinct members, and a sorted set orders its members by a score. This article shows how to use them.

## Prerequisites

- The `Vifaa.ManagedRedis` package, with `IManagedRedisCacheClient` registered as shown in the [Azure Managed Redis overview](index.md). In the examples, `cache` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.ManagedRedis;        // IManagedRedisCacheClient
using Vifaa.ManagedRedis.Models; // ManagedRedisCacheResult
```

- This type, which the examples cache:

```csharp
public sealed record Product(string Id, string Name, decimal Price);
```

## Add list items

`AddListItemsAsync` adds items to the end of a list, or to the start, and returns the new length.

```csharp
await cache.AddListItemsAsync("jobs", new[] { "resize:17", "resize:18" }, TimeSpan.FromHours(1));
```

## Remove the first list item

`RemoveFirstListItemAsync` takes the first item, so a list filled at the end works as a queue. `null` when empty.

```csharp
string? job = await cache.RemoveFirstListItemAsync("jobs");
```

## Remove the last list item

`RemoveLastListItemAsync` takes the last item, so the list works as a stack.

```csharp
string? latest = await cache.RemoveLastListItemAsync("undo:ama");
```

## Get list items

`GetListItemsAsync` reads items by position without removing them. Negative positions count from the end.

```csharp
IReadOnlyList<string> lastTen = await cache.GetListItemsAsync("activity:ama", start: -10);
```

## Get the list length

`GetListLengthAsync` reads the number of items.

```csharp
long waiting = await cache.GetListLengthAsync("jobs");
```

## Trim a list

`TrimListAsync` keeps only the items between two positions, such as the latest 100 after adding to the start.

```csharp
await cache.AddListItemsAsync("activity:ama", new[] { "signed-in" }, TimeSpan.FromDays(7), addToStart: true);
await cache.TrimListAsync("activity:ama", 0, 99);
```

## Add set members

`AddSetMembersAsync` adds members, each kept once, and returns how many were new.

```csharp
long added = await cache.AddSetMembersAsync("online", new[] { "ama", "kofi" }, TimeSpan.FromMinutes(5));
```

## Remove set members

`RemoveSetMembersAsync` removes members.

```csharp
await cache.RemoveSetMembersAsync("online", new[] { "kofi" });
```

## Get set members

`GetSetMembersAsync` reads every member, in no particular order.

```csharp
IReadOnlyList<string> online = await cache.GetSetMembersAsync("online");
```

## Check set membership

`SetMemberExistsAsync` checks whether a member is in the set.

```csharp
bool isOnline = await cache.SetMemberExistsAsync("online", "ama");
```

## Get the set size

`GetSetLengthAsync` reads the number of members.

```csharp
long count = await cache.GetSetLengthAsync("online");
```

## Add sorted set members

`AddSortedSetMembersAsync` adds members with scores, or replaces the scores of members there.

```csharp
await cache.AddSortedSetMembersAsync("leaderboard", new Dictionary<string, double> { ["ama"] = 120, ["kofi"] = 95 }, TimeSpan.FromDays(7));
```

## Increment a score

`IncrementSortedSetScoreAsync` adds to a member's score.

```csharp
double score = await cache.IncrementSortedSetScoreAsync("leaderboard", "kofi", 10, TimeSpan.FromDays(7));
```

## Get members by rank

`GetSortedSetMembersByRankAsync` reads members by position in score order, such as a top 10.

```csharp
foreach (ManagedRedisSortedSetEntry entry in await cache.GetSortedSetMembersByRankAsync("leaderboard", 0, 9, descending: true))
    Console.WriteLine($"{entry.Member}: {entry.Score}");
```

## Get members by score

`GetSortedSetMembersByScoreAsync` reads members whose scores are in a range, such as events in a time window scored by Unix time, with paging.

```csharp
var lastHour = await cache.GetSortedSetMembersByScoreAsync("events",
    minimum: DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds(), take: 50);
```

## Get the rank of a member

`GetSortedSetRankAsync` reads a member's position, from 0, or `null`.

```csharp
long? place = await cache.GetSortedSetRankAsync("leaderboard", "ama", descending: true);
```

## Get the score of a member

`GetSortedSetScoreAsync` reads a member's score, or `null`.

```csharp
double? points = await cache.GetSortedSetScoreAsync("leaderboard", "ama");
```

## Remove sorted set members

`RemoveSortedSetMembersAsync` removes members.

```csharp
await cache.RemoveSortedSetMembersAsync("leaderboard", new[] { "kofi" });
```

## Get the sorted set size

`GetSortedSetLengthAsync` reads the number of members.

```csharp
long players = await cache.GetSortedSetLengthAsync("leaderboard");
```

## Next steps

- [Azure Managed Redis overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IManagedRedisCacheClient` in the API reference](xref:Vifaa.ManagedRedis.IManagedRedisCacheClient)
