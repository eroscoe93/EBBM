using EBBM.Move;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EBBM.Commands;
using TextCopy;

namespace EBBM.Worker
{
    internal static class Developer
    {
        internal static async Task WorkAsDeveloper()
        {
            Random rnd = new Random();
            ChangeFocus.BringMainWindowToFront("devenv");
            
            
            LookingAround.LookAbount(new CancellationToken());

            while (true)
            {
                //Go to VS and start looking at the tabs 
                
                ChangeFocus.ShuffleInternalTabs();
                Thread.Sleep(rnd.Next(0,10000));
                

                //Copy the open tab.
                TextCommands.CopyToClipboard();
                Clipboard vClipboard = new Clipboard();

                string[] lines = vClipboard.GetText().Split(
                    new string[] { Environment.NewLine },
                    StringSplitOptions.None
                );

                var result = await LLM.LLMRoot.SingleMessageChat("Create a single new function that can go in here and do something, only write out the function then stop : " + vClipboard.GetText());

                Console.WriteLine(result);

            }

        }

    }
}
