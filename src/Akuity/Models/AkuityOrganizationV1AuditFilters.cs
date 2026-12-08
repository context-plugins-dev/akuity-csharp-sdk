using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AuditFilters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public IReadOnlyList<string>? Action { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actorId")]
    public IReadOnlyList<string>? ActorId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actorType")]
    public IReadOnlyList<string>? ActorType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonMarketplaceInstall")]
    public AkuityOrganizationV1ObjectFilter? AddonMarketplaceInstall { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonRepos")]
    public AkuityOrganizationV1ObjectFilter? AddonRepos { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addons")]
    public AkuityOrganizationV1ObjectFilter? Addons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiKeys")]
    public AkuityOrganizationV1ObjectFilter? ApiKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdApplication")]
    public AkuityOrganizationV1ObjectFilter? ArgocdApplication { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdCluster")]
    public AkuityOrganizationV1ObjectFilter? ArgocdCluster { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdInstance")]
    public AkuityOrganizationV1ObjectFilter? ArgocdInstance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdProject")]
    public AkuityOrganizationV1ObjectFilter? ArgocdProject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customRoles")]
    public AkuityOrganizationV1ObjectFilter? CustomRoles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k8sResource")]
    public AkuityOrganizationV1ObjectFilter? K8SResource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoAgent")]
    public AkuityOrganizationV1ObjectFilter? KargoAgent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoFreight")]
    public AkuityOrganizationV1ObjectFilter? KargoFreight { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstance")]
    public AkuityOrganizationV1ObjectFilter? KargoInstance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoPromotion")]
    public AkuityOrganizationV1ObjectFilter? KargoPromotion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public long? Limit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("member")]
    public AkuityOrganizationV1ObjectFilter? Member { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationCfg")]
    public AkuityOrganizationV1ObjectFilter? NotificationCfg { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public long? Offset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organization")]
    public AkuityOrganizationV1ObjectFilter? Organization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationInvite")]
    public AkuityOrganizationV1ObjectFilter? OrganizationInvite { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspace")]
    public AkuityOrganizationV1ObjectFilter? Workspace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceMember")]
    public AkuityOrganizationV1ObjectFilter? WorkspaceMember { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AuditFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && ActorId.ValueEquals(other.ActorId)
            && ActorType.ValueEquals(other.ActorType)
            && AddonMarketplaceInstall.ValueEquals(other.AddonMarketplaceInstall)
            && AddonRepos.ValueEquals(other.AddonRepos)
            && Addons.ValueEquals(other.Addons)
            && ApiKeys.ValueEquals(other.ApiKeys)
            && ArgocdApplication.ValueEquals(other.ArgocdApplication)
            && ArgocdCluster.ValueEquals(other.ArgocdCluster)
            && ArgocdInstance.ValueEquals(other.ArgocdInstance)
            && ArgocdProject.ValueEquals(other.ArgocdProject)
            && CustomRoles.ValueEquals(other.CustomRoles)
            && EndTime.ValueEquals(other.EndTime)
            && K8SResource.ValueEquals(other.K8SResource)
            && KargoAgent.ValueEquals(other.KargoAgent)
            && KargoFreight.ValueEquals(other.KargoFreight)
            && KargoInstance.ValueEquals(other.KargoInstance)
            && KargoPromotion.ValueEquals(other.KargoPromotion)
            && Limit.ValueEquals(other.Limit)
            && Member.ValueEquals(other.Member)
            && NotificationCfg.ValueEquals(other.NotificationCfg)
            && Offset.ValueEquals(other.Offset)
            && Organization.ValueEquals(other.Organization)
            && OrganizationInvite.ValueEquals(other.OrganizationInvite)
            && StartTime.ValueEquals(other.StartTime)
            && Workspace.ValueEquals(other.Workspace)
            && WorkspaceMember.ValueEquals(other.WorkspaceMember)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(ActorId);
        hash.AddValue(ActorType);
        hash.AddValue(AddonMarketplaceInstall);
        hash.AddValue(AddonRepos);
        hash.AddValue(Addons);
        hash.AddValue(ApiKeys);
        hash.AddValue(ArgocdApplication);
        hash.AddValue(ArgocdCluster);
        hash.AddValue(ArgocdInstance);
        hash.AddValue(ArgocdProject);
        hash.AddValue(CustomRoles);
        hash.AddValue(EndTime);
        hash.AddValue(K8SResource);
        hash.AddValue(KargoAgent);
        hash.AddValue(KargoFreight);
        hash.AddValue(KargoInstance);
        hash.AddValue(KargoPromotion);
        hash.AddValue(Limit);
        hash.AddValue(Member);
        hash.AddValue(NotificationCfg);
        hash.AddValue(Offset);
        hash.AddValue(Organization);
        hash.AddValue(OrganizationInvite);
        hash.AddValue(StartTime);
        hash.AddValue(Workspace);
        hash.AddValue(WorkspaceMember);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
