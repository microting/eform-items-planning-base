// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsPlanningBase.Infrastructure.Data.Entities;

using System;

public class PlanningSite : PnBase
{
    public DateTime? LastExecutedTime { get; set; }
    public int SiteId { get; set; }
    public int PlanningId { get; set; }
    public virtual Planning Planning { get; set; }
}