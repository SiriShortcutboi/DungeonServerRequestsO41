using System;

public class Program
{
   //Random randInt = new Random();
    public static async Task Main()
    {                           //giving each task a name, listing different tasks, 
                                // and the methods they tie back to
        Console.WriteLine("Waking the Hero from Rito-down Bed...\n");
        var goldTask = GetPlayerGold();
        var inventoryTask = GetPlayerInventoryCount();
        var levelTask = GetPlayerLevel(); 
        var numOfTasks = MeasureTasksReturned();
        Console.WriteLine();
        
        //List<Task> serverPlayerStats = new List<Task>() {goldTask,
        //                                             inventoryTask, 
        //                                                levelTask };

       /*  foreach (Task task in serverPlayerStats)
        {
              string quest = await Task;
        } */
      
        
        await Task.WhenAll(goldTask, 
                        inventoryTask, 
                        levelTask, 
                        numOfTasks
                                    );

        Console.WriteLine($"{goldTask.Result}"); 
    //Task provides a result called.property that we can print
        Console.WriteLine($"{levelTask.Result}");
        Console.WriteLine($"{inventoryTask.Result}");
        Console.WriteLine("Returning int value for # of previous tasks returned:");
        await Task.Delay(4000);
        Console.WriteLine($"{numOfTasks.Result}");
    }


    static async Task<string> GetPlayerGold()
    {
           Console.WriteLine("Starting sidequest for rupees");
           await Task.Delay(1000); 
           return "Acquired 357 rupees";
    } 
    static async Task<string> GetPlayerInventoryCount()
    {
           Console.WriteLine("Rooting through my own backpack ");
           await Task.Delay(3000);//task.delay always needs await to really use Time
           return "Found 1 korok seed ";
           
    } 
    static async Task<string> GetPlayerLevel()
    {
           Console.WriteLine("Engaging in Mid-Level crisis");
           await Task.Delay(3000);
           return "Resolving to kill the Scourge of Divine Beast Vah Ruta... " 
           + "\nMaximum hearts increased to 15";
        
    } 
    static async Task<int> MeasureTasksReturned()
    {
           Console.WriteLine("Measuring Tasks");
           await Task.Delay(3000);
           return 3;
        
    } 

}