module.exports = function () {
    var config = {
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
