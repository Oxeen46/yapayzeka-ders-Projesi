using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class YapayZekaTests
{
    readonly List<GameObject> created = new();

    T Create<T>() where T : Component
    {
        var holder = new GameObject("Test " + typeof(T).Name);
        created.Add(holder);
        return holder.AddComponent<T>();
    }

    [TearDown]
    public void CleanUp()
    {
        foreach (GameObject holder in created) Object.DestroyImmediate(holder);
        created.Clear();
    }

    string[] PlanFrom(Fact start)
    {
        List<GoapAction> plan = GoapPlanner.Plan(new WorldState(start), Fact.Escaped, Create<GoapThief>().Actions);
        return plan?.Select(a => a.name).ToArray();
    }

    [Test]
    public void KulubeBossaAnahtarYolunuSecer() =>
        Assert.AreEqual(new[] { "Anahtarı al", "Minibüsü aç", "Elması al", "Rampadan kaç" }, PlanFrom(Fact.None));

    [Test]
    public void KulubeKorunuyorsaLevyeYolunuSecer() =>
        Assert.AreEqual(new[] { "Levyeyi al", "Camı kır", "Elması al", "Rampadan kaç" }, PlanFrom(Fact.BoothGuarded));

    [Test]
    public void AnahtarVarsaKulubeKorunsaDaKapiyiAcar() =>
        Assert.AreEqual(new[] { "Minibüsü aç", "Elması al", "Rampadan kaç" }, PlanFrom(Fact.BoothGuarded | Fact.HasKey));

    [Test]
    public void ElmasVarsaDogrudanKacar() =>
        Assert.AreEqual(new[] { "Rampadan kaç" }, PlanFrom(Fact.HasDiamond));

    [Test]
    public void AnahtarYoluPahalilasincaLevyeyeDoner()
    {
        IReadOnlyList<GoapAction> actions = Create<GoapThief>().Actions;
        actions.First(a => a.name == "Anahtarı al").extraCost = 50f;
        Assert.AreEqual("Levyeyi al", GoapPlanner.Plan(new WorldState(Fact.None), Fact.Escaped, actions)[0].name);
    }

    [Test]
    public void HedefeUlasilamiyorsaPlanYok() =>
        Assert.IsNull(GoapPlanner.Plan(new WorldState(Fact.None), Fact.Escaped, new List<GoapAction>()));

    [Test]
    public void CanDusukTehditYakinsaIhtiyacCok()
    {
        var need = Create<CompanionNeed>();
        Assert.Greater(need.Evaluate(10f, 1f, 0f), need.interveneAbove);
    }

    [Test]
    public void CanYuksekTehditUzaksaIhtiyacAz()
    {
        var need = Create<CompanionNeed>();
        Assert.Less(need.Evaluate(100f, 25f, 0f), need.warnAbove);
    }

    [Test]
    public void ZorlanmaTekBasinaIhtiyaciArtirir()
    {
        var need = Create<CompanionNeed>();
        Assert.Greater(need.Evaluate(100f, 25f, 1f), need.interveneAbove);
    }

    [Test]
    public void AyniTehditteCanAzaldikcaIhtiyacArtar()
    {
        var need = Create<CompanionNeed>();
        float high = need.Evaluate(100f, 6.5f, 0f), middle = need.Evaluate(60f, 6.5f, 0f), low = need.Evaluate(10f, 6.5f, 0f);
        Assert.Less(high, middle);
        Assert.Less(middle, low);
    }

    class Log { public string text = ""; }

    class LogState : State<Log>
    {
        readonly string id;
        public LogState(string id) => this.id = id;
        public override void Enter(Log log) => log.text += "+" + id;
        public override void Execute(Log log) => log.text += id;
        public override void Exit(Log log) => log.text += "-" + id;
    }

    [Test]
    public void DurumMakinesiCikisVeGirisSirasi()
    {
        var log = new Log();
        var machine = new StateMachine<Log>(log);
        State<Log> a = new LogState("a"), b = new LogState("b");
        machine.ChangeState(a);
        machine.Update();
        machine.ChangeState(b);
        machine.ChangeState(b);
        machine.RevertToPreviousState();
        Assert.AreEqual("+aa-a+b-b+a", log.text);
        Assert.IsTrue(machine.IsIn(a));
    }
}
