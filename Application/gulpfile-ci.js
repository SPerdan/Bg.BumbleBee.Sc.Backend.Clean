var gulp = require("gulp");
var _msbuild = require("msbuild");
var argv = require("yargs").argv;
var debug = require("gulp-debug");
var exec = require('child_process').exec;
var fs = require("fs");
var newer = require("gulp-newer");
var helix = require("./scripts/helix.js");
var path = require("path");
var rename = require("gulp-rename");
var rimrafDir = require("rimraf");
var rimraf = require("gulp-rimraf");
var runSequence = require("run-sequence");
var util = require("gulp-util");

var config;
if (fs.existsSync("./gulp-config.js.user")) {
    config = require("./gulp-config.js.user")();
} else {
    config = require("./gulp-config-ci.js")();
}

module.exports.config = config;
config.buildConfiguration = (argv.buildConfiguration === undefined) ? config.buildConfiguration : argv.buildConfiguration;

var artifactFolder = (argv.artifactDirectory === undefined) ? path.resolve("/3/a") : path.resolve(argv.artifactDirectory);
var tempWebsiteFolder = path.resolve(artifactFolder + "/" + config.buildConfiguration + "/wwwroot/");
var unicornFolder = path.resolve(artifactFolder + "/" + config.buildConfiguration + "/unicorn");
var deployFolder = path.resolve(artifactFolder + "/" + config.buildConfiguration + "/deploy");
var tempXConnectFolder = path.resolve(artifactFolder + "/" + config.buildConfiguration + "-XConnect/wwwroot/");
var tempXConnectDeployFolder = path.resolve(artifactFolder + "/" + config.buildConfiguration + "-XConnect/deploy/");

gulp.task("default", function (callback) {
    config.runCleanBuilds = true;
    return runSequence(
        "Clean",
        "Publish-All-Projects",
        //"XConnect-Copy-GenerateXdbModel-Tool",
        //"XConnect-Execute-GenerateXdbModel-Tool",
        "XConnect-Prepare-Release-Folders",
        "XConnect-Copy-Dlls",
        "XConnect-Copy-Models",
        "Prepare-Files",
        "Copy-Items-For-Unicorn",
        "Copy-Items-For-Deploy",
        "XConnect-Copy-Items-For-Deploy",
        callback);
});

/*****************************
  Initial setup
*****************************/

gulp.task("Clean", function (callback) {
    rimrafDir.sync(path.resolve(artifactFolder));
    callback();
});

gulp.task("Prepare-Files", function (callback) {
    var excludeList = [
        tempWebsiteFolder + "\\bin\\{Sitecore,Lucene,Newtonsoft,System,Microsoft.Web.Infrastructure}*dll",
        tempWebsiteFolder + "\\bin\\*.pdb",
        tempWebsiteFolder + "\\bin\\*.exe",
        tempWebsiteFolder + "\\compilerconfig.json.defaults",
        tempWebsiteFolder + "\\packages.config",
        tempWebsiteFolder + "\\App_Config\\Environment\\{Feature,Foundation,Project}\\*DevSettings.config",
        tempWebsiteFolder + "\\App_Config\\Include\\Unicorn\\Unicorn.*DataProvider.config",
        //tempWebsiteFolder + "\\App_Data\\*",
        "!" + tempWebsiteFolder + "\\bin\\Sitecore.Support*dll",
		"!" + tempWebsiteFolder + "\\App_Data\\Dianoga Tools\\*",
        "!" + tempWebsiteFolder + "\\bin\\Berkeley.{Feature,Foundation,Project}*dll",
        tempWebsiteFolder + "\\App_Config\\Include\\Foundation\\Foundation.Installer.config",
        tempWebsiteFolder + "\\README.md",
        tempWebsiteFolder + "\\bin\\HtmlAgilityPack*dll",
        tempWebsiteFolder + "\\bin\\ICSharpCode.SharpZipLib*dll",
        tempWebsiteFolder + "\\bin\\Microsoft.Extensions.DependencyInjection*dll",
        tempWebsiteFolder + "\\bin\\MongoDB.Driver*dll",
        tempWebsiteFolder + "\\bin\\Microsoft.Web.XmlTransform*dll",
        tempWebsiteFolder + "\\bin\\XConnect\\"
    ];
    console.log(excludeList);

    return gulp.src(excludeList, { read: false }).pipe(rimraf({ force: true }));
});


gulp.task("Copy-Items-For-Unicorn", function () {
    return gulp.src("./src/**/serialization/**/*.yml")
        .pipe(gulp.dest(unicornFolder));
});

gulp.task("Copy-Items-For-Deploy", function () {
    return gulp.src("./deploy/**")
        .pipe(gulp.dest(deployFolder));
});

gulp.task("Publish-All-Projects", function (callback) {
    var msbuild = new _msbuild(callback);
    msbuild.solutionName = config.solutionName + '.sln';
    var overrideParams = [];
    overrideParams.push('/p:Configuration=' + config.buildConfiguration);
    overrideParams.push('/p:DeployOnBuild=true');
    overrideParams.push('/p:DeployDefaultTarget=WebPublish');
    overrideParams.push('/p:WebPublishMethod=FileSystem');
    overrideParams.push('/p:DeleteExistingFiles=false');
    overrideParams.push('/p:publishUrl=' + tempWebsiteFolder);
    overrideParams.push('/v:' + config.buildVerbosity);
    //overrideParams.push('/m');
    //overrideParams.push('/restore');
    msbuild.config('overrideParams', overrideParams);
    msbuild.config('version', config.buildToolsVersion);
    msbuild.build();

    msbuild.on('data', function (stdout) {
        if (stdout) {
            var log = util.log, colors = util.colors;
            log('MSBUILD STDOUT OUTPUT: ' + colors.green(stdout.toString()));
        }
    });

    msbuild.on('error', function (error, stderr) {
        var log = util.log, colors = util.colors;
        log('MSBUILD ERROR OUTPUT: Publish-All-Projects gulp task error exit code - ' + colors.red(error));
        if (stderr) {
            log('MSBUILD STDERR OUTPUT: ' + colors.red(stderr.toString()));
        }
        throw error;
    });

    msbuild.on('exit', function (code) {
        if (code !== 0) {
            var log = util.log, colors = util.colors;
            log('MSBUILD EXIT OUTPUT: MSBuild process exited with code ' + colors.red(code));
        }
    });
});

gulp.task("XConnect-Copy-GenerateXdbModel-Tool", function () {
    var root = "./src";
    var exeFile = root + "/**/code/bin/Tools.GenerateXdbModel.exe";
    var destination = tempWebsiteFolder + "/bin/";
    return gulp.src(exeFile, { base: root })
        .pipe(rename({ dirname: "" }))
        .pipe(newer(destination))
        .pipe(debug({ title: "Copying to bin" }))
        .pipe(gulp.dest(destination));
});

gulp.task("XConnect-Execute-GenerateXdbModel-Tool", function (callback) {
    var options = {
        continueOnError: false, // default = false, true means don't emit error event
        pipeStdout: false, // defaultcustomTemplatingThing: "test"
    };
    var targetPath = tempWebsiteFolder + "\\bin";
    var exePath = tempWebsiteFolder + "\\bin\\Tools.GenerateXdbModel.exe";
    return exec("Powershell.exe -executionpolicy remotesigned " + exePath + " '" + targetPath + "'", options, function (err, stdout, stderr) {
        console.log(stdout);
        console.log(stderr);
        if (err) console.log(err);
        callback(err);
    });
});

gulp.task("XConnect-Prepare-Release-Folders", function () {
    return gulp.src('*.*', { read: false })
        .pipe(gulp.dest(tempXConnectFolder))
        .pipe(gulp.dest(tempXConnectFolder + '/bin'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/Models'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/IndexWorker'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/IndexWorker/App_Data'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/IndexWorker/App_Data/Models'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/ProcessingEngine'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/ProcessingEngine/App_Data'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/ProcessingEngine/App_Data/Models'));
});

gulp.task("XConnect-Copy-Dlls", function () {
    return gulp.src(tempWebsiteFolder + "/bin/XConnect/bin/*.dll")
        .pipe(gulp.dest(tempXConnectFolder + '/bin'));
});

gulp.task("XConnect-Copy-Items-For-Deploy", function () {
    return gulp.src("./deploy/**")
        .pipe(gulp.dest(tempXConnectDeployFolder));
});

gulp.task("XConnect-Copy-Models", function () {
    return gulp.src(tempWebsiteFolder + "/bin/XConnect/Models/*.json")
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/Models'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/IndexWorker/App_Data/Models'))
        .pipe(gulp.dest(tempXConnectFolder + '/App_Data/jobs/continuous/ProcessingEngine/App_Data/Models'))
        ;
});