using Util;

Util.Util util = new Util.Util();

util.RenderLogo();
Thread.Sleep(3000);

int userInfo = util.GatherUserInformation();

if (userInfo == 1)
{
    Thread.Sleep(1000);
    Console.Write("\nConfirm (Y/N): ");
    string yn = Console.ReadLine();
    if (yn == "Y" || yn == "y")
    {
        Thread.Sleep(100);
        Console.Clear();
        util.CloneData();
    }
    else if (yn == "N" || yn == "n")
    {

    }
}
else
{
    return;
}
