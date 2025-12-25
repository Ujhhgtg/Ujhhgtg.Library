//using Spectre.Console;

//namespace Ujhhgtg.Library;

//public static class TuiUtils
//{
//    public static void ShowProgress(string[] strTasks, Action<ProgressTask[]> action)
//    {
//        AnsiConsole.Progress()
//                   .AutoClear(false)
//                   .Start(ctx =>
//                    {
//                        var tasks = new ProgressTask[strTasks.Length];
//                        for (var index = 0; index < strTasks.Length; index++)
//                        {
//                            var task = ctx.AddTask(strTasks[index]);
//                            tasks[index] = task;
//                        }

//                        action(tasks);
//                    });
//    }
//}
