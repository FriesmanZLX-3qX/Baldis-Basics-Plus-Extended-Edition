using BaldisBasicsPlusExtendedEdition.Cache;
using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.Reflection;
using System.Reflection;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;
using BaldisBasicsPlusExtendedEdition.Helpers;
namespace BaldisBasicsPlusExtendedEdition.Game.Activities;

public class ExtendedMathMachine : MathMachine, IPrefab
{
    private static readonly FieldInfo signText = AccessTools.Field(typeof(MathMachine), "signText");
    private static readonly FieldInfo val1Text = AccessTools.Field(typeof(MathMachine), "val1Text");
    private static readonly FieldInfo val2Text = AccessTools.Field(typeof(MathMachine), "val2Text");
    private static readonly FieldInfo answerText = AccessTools.Field(typeof(MathMachine), "answerText");
    private static readonly FieldInfo answer = AccessTools.Field(typeof(MathMachine), "answer");
    private static readonly FieldInfo addition = AccessTools.Field(typeof(MathMachine), "addition");
    private static readonly FieldInfo correctMat = AccessTools.Field(typeof(MathMachine), "correctMat");
    private static readonly FieldInfo incorrectMat = AccessTools.Field(typeof(MathMachine), "incorrectMat");
    private static readonly FieldInfo defaultMat = AccessTools.Field(typeof(MathMachine), "defaultMat");
    private int currentOperand1;
    private int currentOperand2;
    private string currentOperator;

    private class MathProblem
    {
        public int Operand1;
        public int Operand2;
        public int Answer;
        public string Operator;
    }

    internal void GenerateProblem()
    {
        TMP_Text sign = (TMP_Text)signText.GetValue(this);
        TMP_Text val1 = (TMP_Text)val1Text.GetValue(this);
        TMP_Text val2 = (TMP_Text)val2Text.GetValue(this);
        TMP_Text result = (TMP_Text)answerText.GetValue(this);
        result.text = "?";
        List<int> avaliableAnswers = [];
        foreach (MathMachineNumber number in currentNumbers)
        {
            if (number.Available) avaliableAnswers.Add(number.Value);
        }
        int x = 0;
        int y = 0;
        int answerValue = -1;
        List<MathProblem> validProblems = [];
        for (int dividend = 0; dividend <= 9; dividend++)
        {
            for (int divisor = 1; divisor <= 9; divisor++)
            {
                if (dividend % divisor != 0) continue;
                int quotient = dividend / divisor;
                if (avaliableAnswers.Contains(quotient)) validProblems.Add(new()
                {
                    Operand1 = dividend,
                    Operand2 = divisor,
                    Answer = quotient,
                    Operator = "/"
                });
            }
        }

        for (int a = 0; a <= 9; a++)
        {
            for (int b = 0; b <= 9; b++)
            {
                int product = a * b;
                if (product > 9) continue;
                if (!avaliableAnswers.Contains(product)) continue;
                validProblems.Add(new()
                {
                    Operand1 = a,
                    Operand2 = b,
                    Answer = product,
                    Operator = "×"
                });
            }
        }

        for (int baseValue = 0; baseValue <= 9; baseValue++)
        {
            for (int exponent = 0; exponent <= 3; exponent++)
            {
                //do you want the indeterminate 0^0 case, idiot?
                if (baseValue == 0 &&  exponent == 0) continue;
                int bigAnswer = (int)Math.Pow(baseValue, exponent);
                if (bigAnswer > 9) continue;
                if (!avaliableAnswers.Contains(bigAnswer)) continue;
                validProblems.Add(new()
                {
                    Operand1 = baseValue,
                    Operand2 = exponent,
                    Answer = bigAnswer,
                    Operator = "^"
                });
            }
        }

        for (int n = 0; n <= 9; n++)
        {
            int factorial = 1;
            for (int i = 2; i <= n; i++)
            {
                factorial *= i;
            }
            if (factorial > 9) break;
            if (!avaliableAnswers.Contains(factorial)) continue;
            validProblems.Add(new()
            {
                Operand1 = n,
                Operand2 = -1,
                Answer = factorial,
                Operator = "!"
            });
        }

        for (int dividend = 0; dividend <= 9; dividend++)
        {
            for (int divisor = 1; divisor <= 9; divisor++)
            {
                int remainder = dividend % divisor;
                if (!avaliableAnswers.Contains(remainder)) continue;
                validProblems.Add(new()
                {
                    Operand1 = dividend,
                    Operand2 = divisor,
                    Answer = remainder,
                    Operator = "%"
                });
            }
        }

        if (validProblems.Count > 0)
        {
            MathProblem problem = validProblems[UnityEngine.Random.Range(0, validProblems.Count)];
            x = problem.Operand1;
            y = problem.Operand2;
            answerValue = problem.Answer;
            currentOperand1 = x;
            currentOperand2 = y;
            currentOperator = problem.Operator;
            sign.text = problem.Operator;
            val1.text = x.ToString();
            val2.text = currentOperator == "!" ? "" : y.ToString();
            answer.SetValue(this, answerValue);
            addition.SetValue(this, false);
        }

    }

    public override void Corrupt(bool val)
    {
        base.Corrupt(val);
        if (val)
            return;
        TMP_Text sign = (TMP_Text)signText.GetValue(this);
        TMP_Text val1 = (TMP_Text)val1Text.GetValue(this);
        TMP_Text val2 = (TMP_Text)val2Text.GetValue(this);
        TMP_Text result = (TMP_Text)answerText.GetValue(this);
        sign.text = currentOperator;
        val1.text = currentOperand1.ToString();
        val2.text = currentOperator == "!" ? "" : currentOperand2.ToString();
        result.text = "?";
    }

    public void InitializePrefab(int variant)
    {
        AccessTools.Field(typeof(MathMachine), "exteriorSignPrefab").SetValue(this, ObjectHelper.CreateActivityWallSign("WallSign_ExtendedMathMachine", AssetCache.sprites["emm_wallsign_right"], AssetCache.sprites["emm_wallsign_left"]));
        GetComponentInChildren<ClickableLink>().ReflectionSetVariable("link", this);
        MeshRenderer renderer = GetComponentInChildren<MeshRenderer>();
        Material[] materials = renderer.materials;
        materials[0] = new(materials[0]);
        materials[1] = new(materials[1]);
        materials[2] = materials[1];
        materials[0].SetMainTexture(AssetCache.textures["emm_front_default"]);
        materials[1].SetMainTexture(AssetCache.textures["emm_side"]);
        renderer.materials = materials;
        correctMat.SetValue(this, new Material((Material)correctMat.GetValue(this)));
        incorrectMat.SetValue(this, new Material((Material)incorrectMat.GetValue(this)));
        defaultMat.SetValue(this, new Material((Material)defaultMat.GetValue(this)));
        ((Material)correctMat.GetValue(this)).SetMainTexture(AssetCache.textures["emm_front_right"]);
        ((Material)incorrectMat.GetValue(this)).SetMainTexture(AssetCache.textures["emm_front_wrong"]);
        ((Material)defaultMat.GetValue(this)).SetMainTexture(AssetCache.textures["emm_front_default"]);
        baldiPause = 7f;
    }
}
