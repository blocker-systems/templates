using BlockerSystems.Start.Services;

try
{
    var demoSvc = new DemoSvc();
    var result = await demoSvc.GetDemoAsync("BadRequestError");
}
catch(Exception x)
{
    Console.WriteLine(x.Message);
}
