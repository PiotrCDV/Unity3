using UnityEngine;

namespace Commands
{
    public partial class CommandsManager : MonoBehaviour
    {
        [Command("AddMoney", "Adds money to the player")]
        public void AddMoneyCommand(int amount)
        {
            TestMoney.Instance.AddMoney(amount);

        }

        [Command("ResetMoney", "Reset money")]
        public void ResetMoneyCommand()
        {
            TestMoney.Instance.ResetMoney();

        }
    }
}
