using UnityEngine;
using UnityEngine.InputSystem;
using DIALOGUE;

namespace TESTING
{
    public class Testing_Architect : MonoBehaviour
    {
        DialogueSystem ds;
        TextArchitect architect;

        public TextArchitect.BuildMethod bm = TextArchitect.BuildMethod.instant;

        string[] testSentences = new string[]
        {
            "Aduh coy panas banget ya hari ini, pengen nyebur ke kolam renang deh.",
            "Gimana nih, besok mau makan apa ya? Kayaknya udah bosen sama nasi goreng terus.",
            "Eh, kamu udah nonton film yang baru rilis itu belum? Katanya seru banget loh!",
            "Aku lagi pengen banget jalan-jalan ke pantai, tapi belum ada temen nih. Ada yang mau ikut gak?",
            "Tadi pagi aku ketemu sama mantan di supermarket, awkward banget deh.",
            "Gimana sih cara bikin kue yang enak? Aku pengen coba resep baru nih.",
            "Eh, kamu tau gak sih kalau besok ada konser musik di kota? Kayaknya seru deh, pengen banget nonton tapi gak punya tiket.",
            "Aku lagi pengen banget belajar main gitar, tapi gak tau mulai dari mana nih. Ada yang bisa kasih tips gak?"
        };


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            ds = DialogueSystem.instance;
            architect = new TextArchitect(ds.dialogueContainer.dialogueText);
            architect.buildMethod = TextArchitect.BuildMethod.fade;
        }

        // Update is called once per frame
        void Update()
        {
            if (bm != architect.buildMethod)
            {
                architect.buildMethod = bm;
                architect.Stop();
            }

            if (Keyboard.current != null && Keyboard.current.sKey.wasPressedThisFrame)
            {
                architect.Stop();
            }

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (architect.isBuilding)
                {
                    if (!architect.hurryUp)
                        architect.hurryUp = true;
                    else
                        architect.ForceComplete();
                }
                else
                    architect.Build(testSentences[Random.Range(0, testSentences.Length)]);
            }
            else if (Keyboard.current != null && Keyboard.current.aKey.wasPressedThisFrame)
            {
                architect.Append(" " + testSentences[Random.Range(0, testSentences.Length)]);
            }
        }
    }
}

