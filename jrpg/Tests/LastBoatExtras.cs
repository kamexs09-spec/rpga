using System;
using System.IO;
using System.Linq;

// Optional standalone matrix. Compile alongside CampaignTests with /main:BoatMatrix.
public static class BoatMatrix {
    public static void Main(){Chronicle.MixedBoatRoutes();}
}
public sealed partial class Chronicle {
    public static void MixedBoatRoutes(){
        CheckPierResumes();
        for(int mask=0;mask<8;mask++){
            bool cafe=(mask&1)!=0,dry=(mask&2)!=0,roof=(mask&4)!=0;
            demoFile=Path.Combine(Path.GetTempPath(),"mixed-"+Guid.NewGuid()+".sav");
            File.WriteAllLines(demoFile+".haesol-main-08",AraFixtures[mask%4].Split('|'));
            NewHost();InputMain("1 1 1 1 3 1 1 1 1 1");
            WalkTo(500,320);InputMain("ok 1 1");
            WalkTo(780,435);InputMain("ok 1");
            if(cafe){WalkTo(795,430);InputMain("ok 2 1 2");}
            WalkTo(480,330);InputMain("ok 1 1");
            WalkTo(175,420);InputMain("ok 1");
            WalkTo(190,390);InputMain(roof?"ok 2 1":"ok 1 1");
            WalkTo(1070,330);InputMain("ok");
            if(dry)InputMain("2 2 2 1");
            InputMain("1 1 1 1 1 1");
            // Enter, fail after the second attack, retry and hold the saved final turn.
            InputMain("1 1 1 1 1 1 1 1 1 2 1 1 1 1");ResumeMain();
            ExpectText("마지막 행동");
            VerifyMain(run.Has("redRoofs")==roof&&run.Has("paperWay")!=roof&&run.Has("dryPaper")==dry
                &&run.Has("beanEaten")==cafe&&run.Has("mirrorRetry"),"matrix");
            InputMain("2 1 1 1");ResumeMain();
            BoatChecks(mask,"mixed");
            VerifyMain(run.Has("anchorFirst")==((mask%4)<2)&&run.Has("sailFirst")==dry,"branch");
        }
    }
    static void CheckPierResumes(){
        demoFile=Path.Combine(Path.GetTempPath(),"protected-"+Guid.NewGuid()+".sav");
        var paths=new[]{"",".haesol",".haesol-main"}.Concat(
            Enumerable.Range(2,8).Select(i=>".haesol-main-"+i.ToString("00")))
            .Select(s=>demoFile+s).ToArray();
        foreach(string file in paths)File.WriteAllText(file,"keep-"+file);
        File.WriteAllLines(paths.Last(),BoatRows[0].Split('|'));
        var original=paths.Select(File.ReadAllBytes).ToArray();
        NewHost();InputMain("1");ExpectText("해저 단층");
        int signals=0;
        foreach(string name in new[]{"eightReplies","fallStop","pierSplit","liveBell","capsize",
            "wetGlass","pierCall","beforeSnag","rockTurn","lastThumb","allAshore","slackBell",
            "emptySpan","wheelStill","bellWeight"}){
            InputMain("1");ResumeMain();
            string view=Inspect();
            VerifyMain(run.scene==name&&!view.Contains("해저 단층")&&!view.Contains("마지막 통학선이 떠난다"),name);
            VerifyMain((view.Contains("종추"))==(name=="bellWeight"),"bell reveal");
            VerifyMain(run.Has("blankTube")&&run.Has("captainList")!=run.Has("listAfloat"),"custody");
            if(view.Contains(FerryBell))signals++;
        }
        VerifyMain(signals==3,"bell count");
        for(int i=0;i<paths.Length;i++)
            VerifyMain(original[i].SequenceEqual(File.ReadAllBytes(paths[i])),"protected "+paths[i]);
        Console.WriteLine("PIER RESUMES PASS");
    }
}
