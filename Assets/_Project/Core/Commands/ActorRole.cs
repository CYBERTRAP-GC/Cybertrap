namespace Cybertrap.Core.Commands
{
    /// <summary>
    /// Who is acting, as far as rights are concerned: the five player roles of the crisis cell (US52),
    /// the trainer who follows a team session (ADR 0003) and the system (scenario, attacker).
    /// Provisional: the rights of each role come from data in T132.
    /// </summary>
    public enum ActorRole
    {
        System,
        Trainer,
        CrisisLead,
        CommunicationLead,
        SystemsAdmin,
        NetworkAdmin,
        SocAnalyst,
    }
}
