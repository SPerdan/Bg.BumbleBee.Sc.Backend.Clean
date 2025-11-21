module.exports = function () {
  var instanceRoot = "C:\\inetpub\\wwwroot\\dev.berkeley.local";
  var config = {
    websiteRoot: instanceRoot + "\\",
    sitecoreLibraries: instanceRoot + "\\bin",
    licensePath: instanceRoot + "\\App_Data\\license.xml",
    packageXmlBasePath: ".\\src\\Project\\BGWebsite\\code\\App_Data\\packages\\bgwebsite.xml",
    packagePath: instanceRoot + "\\App_Data\\packages",
    solutionName: "BG.BumbleBee.SC",
    buildConfiguration: "Debug",
    buildToolsVersion: '17.0', // Updated to 17.0 for compatibility with newer Visual Studio versions S.Perdan on 2025-07-02
    buildMaxCpuCount: 0,
    buildVerbosity: "normal",
    buildPlatform: "Any CPU",
    publishPlatform: "AnyCpu",
    runCleanBuilds: false
  };
  return config;
}
