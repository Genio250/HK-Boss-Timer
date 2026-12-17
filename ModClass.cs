using HKTimer;
using Modding;
using Satchel;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace BossTimer
{
    public class BossTimer : Mod
    {
        public BossTimer() : base("Boss Timer") { }
        public override string GetVersion() => "1.0";
        public override void Initialize()
        {
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += SceneChanged;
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
                    Log("Starting Timer");
                    if (currenttimer != null)
                    {
                        currenttimer.StartTimer();
                    }
                    else Log("No timer found");
                });
            }, 0);
            GameObject Corpse = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(go => go.name == "Corpse HK Prime(Clone)");
            Corpse.LocateMyFSM("corpse").InsertCustomAction("Music", () =>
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
            var fsm = GameObject.Find("Boss Control").LocateMyFSM("Control");
            fsm.AddCustomAction("Battle Start", () =>
            {
                Log("Starting Timer");
                if (currenttimer != null)
                {
                    currenttimer.StartTimer();
                }
                else Log("No timer found");

                var fsm2 = GameObject.Find("Absolute Radiance").LocateMyFSM("Control");
                fsm2.InsertCustomAction("Final Impact", () =>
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
                }, 0);
            });
        }
    }
}