using WoowzEngine;

namespace WoowzCore;

public static class Game{
    public static int Main(string[] Args){
        try{
            WE.Start("WoowzCore");

            WE.CreateMainWindow();
            
            WE.CreateCycle(TD => {}, TD => { if(WE.MainWindow.Alive){ WE.MainWindow.Render(); } });
            
        }catch(Exception e){
            Logger.Fatal("Произошла фатальная ошибка внутри WoowzCore!", e);
            return 1;
        }

        return 0;
    }
}