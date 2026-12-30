// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsPlanningBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microting.eForm.Infrastructure.Data.Entities;

public class PlanningNameTranslation : PnBase
{
    [StringLength(250)]
    public string Name { get; set; }
    public int LanguageId { get; set; }

    public int PlanningId { get; set; }

    public virtual Planning Planning { get; set; }

}