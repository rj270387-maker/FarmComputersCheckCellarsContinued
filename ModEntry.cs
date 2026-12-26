using System;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using System.Runtime.CompilerServices;
using System.Linq;

namespace FarmComputersCheckCellars;

    public class ModEntry : Mod
    {
        private readonly CellarCount cellar = new();

        public override void Entry(IModHelper helper)
        {
        helper.Events.Display.MenuChanged += OnMenuChanged;   
        }

        private void OnMenuChanged(object sender,MenuChangedEventArgs e)
        {
            if (e.NewMenu is not DialogueBox dialogueBox || dialogueBox.isQuestion || dialogueBox.dialogues.Count !=1)
                return;

            string firstDialogue = dialogueBox.dialogues[0];
            string rawFarm = Game1.content.LoadString("Strings\\StringsFromCSFiles:FarmComputer_Intro_Farm");
            
            string[] farmParts = rawFarm.Split("{0}",StringSplitOptions.RemoveEmptyEntries);
            string farmStatic = farmParts.Length > 0?farmParts.OrderByDescending(p=>p.Length).First().Trim(): "";
          

            if (!string.IsNullOrEmpty(farmStatic) && firstDialogue.Contains(farmStatic))
            {
                string cellarPage = cellar.GetComputerIntro();
                if (!string.IsNullOrWhiteSpace(cellarPage))
                {
                    Game1.activeClickableMenu = new DialogueBox(new System.Collections.Generic.List<string>{firstDialogue, cellarPage});
                }
       
            }
        }
    }