using HKTimer;
using Modding;
using Satchel;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace BossTimer
{
    public class BossTimer : Mod
    {
        public BossTimer() : base("Boss Timer") { }
        public override string GetVersion() => "1.1";
        public override void Initialize()
        {
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += SceneChanged;
            //ModHooks.HeroUpdateHook += Hotkeys;
        }

        private void Hotkeys()
        {

        }

        public bool qstop = true;
        HKTimer.Timer currenttimer = null;
        HKTimer.TriggerManager currenttrigger = null;

        public HKTimer.Timer FindTimers()
        {
            HKTimer.Timer[] allTimers = UnityEngine.Object.FindObjectsOfType<HKTimer.Timer>();

            if (allTimers != null && allTimers.Length > 0)
            {
                foreach (var timer in allTimers)
                {
                    Log("Found: " + timer);
                    return timer;
                }
            }
            else
            {
                Log("No HKTimer instances found in the current scene!");
                return null;
            }
            return null;
        }
        
        public HKTimer.TriggerManager FindTriggers()
        {
            HKTimer.TriggerManager[] allTimers = UnityEngine.Object.FindObjectsOfType<HKTimer.TriggerManager>();

            if (allTimers != null && allTimers.Length > 0)
            {
                foreach (var timer in allTimers)
                {
                    Log("Found: " + timer);
                    return timer;
                }
            }
            else
            {
                Log("No HKTimer instances found in the current scene!");
                return null;
            }
            return null;
        }

        public void BattleStart()
        {
            Log("Starting Timer");
            if (currenttimer != null)
            {
                currenttimer.StartTimer();
            }
            else Log("No timer found");
        }

        public void BattleWon()
        {
            if (currenttimer != null)
            {
                currenttimer.PauseTimer();
            }
            else Log("No timer found");

            if (currenttrigger != null)
            {
                currenttrigger.UpdatePB();
            }
            else Log("No timer found");
            qstop = false;
        }

        private void SceneChanged(UnityEngine.SceneManagement.Scene arg0, UnityEngine.SceneManagement.Scene arg1)
        {
            if (arg1.name.Contains("GG_Hollow_Knight"))
            {
                GameManager.instance.StartCoroutine(PureVessel());
            }
            if (arg1.name.Contains("GG_Radiance"))
            {
                GameManager.instance.StartCoroutine(AbsRad());
            }
            if (arg1.name.Contains("GG_Workshop"))
            {
                GameManager.instance.StartCoroutine(Stopper());
            }
            else qstop = true;
        }
        public IEnumerator Stopper()
        {
            yield return new WaitForFinishedEnteringScene();
            if (qstop)
            {
                if (currenttimer != null)
                {
                    currenttimer.ResetTimer();
                }
                else Log("No timer found");
            }
        }
        public IEnumerator PureVessel()
        {
            Log("Found PV");
            yield return new WaitForFinishedEnteringScene();
            qstop = true;
            currenttimer = FindTimers();
            currenttrigger = FindTriggers();
            if (currenttimer != null)
            {
                currenttimer.ResetTimer();
            }
            else Log("No timer found");
            var fsm = GameObject.Find("HK Prime").LocateMyFSM("Control");

            fsm.InsertCustomAction("Intro Idle", () =>
            {
                Satchel.CoroutineHelper.WaitForSecondsBeforeInvoke(0.25f, () =>
                {
                    BattleStart();
                });
            }, 0);
            GameObject Corpse = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(go => go.name == "Corpse HK Prime(Clone)");
            Corpse.LocateMyFSM("corpse").InsertCustomAction("Music", () =>
            {
                BattleWon();
            },0);
        }

        public IEnumerator AbsRad()
        {
            Log("Found AbsRad");
            yield return new WaitForFinishedEnteringScene();
            qstop = true;
            currenttimer = FindTimers();
            currenttrigger = FindTriggers();
            if (currenttimer != null)
            {
                currenttimer.ResetTimer();
            }
            else Log("No timer found");
            var fsm = GameObject.Find("Boss Control").LocateMyFSM("Control"); //Boss Control, Control, Battle Start
            fsm.AddCustomAction("Flash Down", () =>
            {
                GameObject Title = fsm.FsmVariables.GetFsmGameObject("Boss Title").Value;
                Title.AddComponent<FaderDetection>();
                Title.GetComponent<FaderDetection>().THETIMER = currenttimer;

                var fsm2 = GameObject.Find("Absolute Radiance").LocateMyFSM("Control");
                fsm2.InsertCustomAction("Final Impact", () =>
                {
                    BattleWon();
                }, 0);
            });
        }

        public class FaderDetection : MonoBehaviour
        {
            public void FixedUpdate()
            {
                FadeGroup Fading = gameObject.GetComponent<FadeGroup>();
                if(Fading != null)
                {
                    FieldInfo alphaField = typeof(FadeGroup).GetField(
                        "currentAlpha",
                        BindingFlags.NonPublic | BindingFlags.Instance
                    );

                    float ALPHA = (float)alphaField?.GetValue(Fading);
                    Modding.Logger.Log("Current Alpha: " + ALPHA);

                    if(ALPHA < 0.02)
                    {
                        Modding.Logger.Log("Alpha under 0.02 found");
                        TIMER();
                        gameObject.RemoveComponent<FaderDetection>();
                    }
                }
            }

            public HKTimer.Timer THETIMER = null;

            private void TIMER()
            {
                Modding.Logger.Log("Starting Timer");
                if (THETIMER != null)
                {
                    THETIMER.StartTimer();
                }
                else Modding.Logger.Log("No timer found");
            }
        }
    }
}