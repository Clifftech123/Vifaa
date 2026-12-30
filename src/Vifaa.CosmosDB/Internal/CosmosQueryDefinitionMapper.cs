namespace Vifaa.CosmosDB.Internal;

/// <summary>Turns a Vifaa query into the SDK's <see cref="QueryDefinition"/>.</summary>
internal static class CosmosQueryDefinitionMapper {
    internal static QueryDefinition ToQueryDefinition(CosmosItemQuery query) =>
        query.Parameters.Aggregate(
            new QueryDefinition(query.Text),
            (definition, parameter) => definition.WithParameter(parameter.Key, parameter.Value));
}
