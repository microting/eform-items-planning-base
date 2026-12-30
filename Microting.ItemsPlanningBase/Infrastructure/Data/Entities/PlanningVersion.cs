// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsPlanningBase.Infrastructure.Data.Entities;

using System;
using Enums;
using System.ComponentModel.DataAnnotations.Schema;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

public class PlanningVersion : BaseEntity
{
    public string Description { get; set; }

    public int RepeatEvery { get; set; }

    public RepeatType RepeatType { get; set; }

    public DateTime? RepeatUntil { get; set; }

    public int? RepeatEndMode { get; set; }

    public int? RepeatOccurrences { get; set; }

    public DayOfWeek? DayOfWeek { get; set; }

    public int? DayOfMonth { get; set; }

    public int? RepeatOrdinalWeek { get; set; }

    public DateTime? LastExecutedTime { get; set; }

    public DateTime? NextExecutionTime { get; set; }

    public bool DoneInPeriod { get; set; }

    public bool PushMessageSent { get; set; }

    public DateTime StartDate { get; set; }

    public bool Enabled { get; set; }

    public int RelatedEFormId { get; set; }

    public string RelatedEFormName { get; set; }

    [ForeignKey("Planning")]
    public int PlanningId { get; set; }

    public bool DeployedAtEnabled { get; set; }

    public bool DoneAtEnabled { get; set; }

    public bool DoneByUserNameEnabled { get; set; }

    public bool UploadedDataEnabled { get; set; }

    public bool LabelEnabled { get; set; }

    public bool DescriptionEnabled { get; set; }

    public bool PlanningNumberEnabled { get; set; }

    public bool LocationCodeEnabled { get; set; }

    public bool BuildYearEnabled { get; set; }

    public bool TypeEnabled { get; set; }

    public bool NumberOfImagesEnabled { get; set; }

    public string SdkFolderName { get; set; }

    public string SdkParentFolderName { get; set; }

    public string PlanningNumber { get; set; }

    public string LocationCode { get; set; }

    public string BuildYear { get; set; }

    public string Type { get; set; }

    public int? SdkFolderId { get; set; }

    public int DaysBeforeRedeploymentPushMessage { get; set; }

    public bool DaysBeforeRedeploymentPushMessageRepeat { get; set; }

    public bool PushMessageOnDeployment { get; set; }

    public bool IsLocked { get; set; }

    public bool IsEditable { get; set; }

    public bool IsHidden { get; set; }

    public bool ShowExpireDate { get; set; }

    public int ExpireInYears { get; set; }

    public int? ReportGroupPlanningTagId { get; set; }
}