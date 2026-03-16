using WLO;
using WoowzEngine;

namespace WoowzCore;

public static class Game{
    public static int Main(string[] Args){
        try{
            WE.Start("WoowzCore");
            
            Window = new Window();
            
            WE.CreateCycle(TD => {}, TD => { if(Window.Alive){ Window.RenderMessage("HELP ME X2", ColorB.Gray); } });
            
        }catch(Exception e){
            Logger.Fatal("Произошла фатальная ошибка внутри WoowzCore!", e);
            return 1;
        }

        return 0;
    }
    
    public static Window Window;
}