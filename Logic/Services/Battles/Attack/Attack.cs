public class Attack : IAttack
{
    public Attack()
    {
        RegisterStateAndWorkflow();
    }

    private void RegisterStateAndWorkflow()
    {
        /// <summary>
        /// register all state in attack workflow
        /// </summary>

    }

    IAttack IAttack.Attack()
    {
        return this;
    }
}