// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.ItemsPlanningBase.Infrastructure.Data.Entities;

public class PlanningsTags : PnBase
{
    public int PlanningTagId { get; set; }

    public virtual PlanningTag PlanningTag { get; set; }

    public int PlanningId { get; set; }

    public virtual Planning Planning { get; set; }
}