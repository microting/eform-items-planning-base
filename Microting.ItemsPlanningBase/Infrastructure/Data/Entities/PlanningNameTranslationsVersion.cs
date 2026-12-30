// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


namespace Microting.ItemsPlanningBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using Microting.eForm.Infrastructure.Data.Entities;
using System.ComponentModel.DataAnnotations.Schema;

public class PlanningNameTranslationVersion : eFormApi.BasePn.Infrastructure.Database.Base.BaseEntity
{
    [StringLength(250)]
    public string Name { get; set; }

    public int LanguageId { get; set; }

    public int PlanningId { get; set; }

    public int PlanningNameTranslationId { get; set; }

    public virtual PlanningNameTranslation PlanningNameTranslation { get; set; }
}