using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Spt.Tables;
using WTTServerCommonLib.Helpers;


namespace ModularM4.Helpers
{
    [Injectable]
    public class EcoQuestHelper(TemplateTable templateTable, ISptLogger<EcoQuestHelper> logger, QuestHelper questHelper)
    {

        // Define weapon IDs
        // ReSharper disable InconsistentNaming
        // ReSharper disable IdentifierTypo
        //snipers
        //shotguns
        private const string MODULAR_M4 = "6b0a1d31a93d1860988de2d1";
        //smg
        //pistols
        
        //rifles 
        //dmr
        
        // Weapon Mods
        
        public void ModifyQuests()
        {
            var quests = templateTable.Quests;

            // ReSharper disable CommentTypo
            // ====================== PRAPOR QUESTS ======================

            // District Patrol (64e7b9bffd30422ed03dad38)
            questHelper.AddWeaponsToKillCondition(quests, "64e7b9bffd30422ed03dad38", [
                MODULAR_M4
            ]);
            
        }
    }
}
