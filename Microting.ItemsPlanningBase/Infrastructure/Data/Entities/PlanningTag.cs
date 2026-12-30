// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsPlanningBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
public class PlanningTag : PnBase
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public bool IsLocked { get; set; }
}