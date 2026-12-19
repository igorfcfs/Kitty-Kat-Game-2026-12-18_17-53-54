using UnityEditor;
using UnityEngine;

/// <summary>Inspector mais limpo para os passos do Roteiro: mostra só os campos que o tipo escolhido usa.</summary>
[CustomPropertyDrawer(typeof(Passo))]
public class PassoDrawer : PropertyDrawer
{
    static string[] Campos(Passo.Tipo t)
    {
        switch (t)
        {
            case Passo.Tipo.Falar:
            case Passo.Tipo.Dica: return new[] { "falas" };
            case Passo.Tipo.TextoNaKat: return new[] { "texto", "cor", "numero" };
            case Passo.Tipo.TextoNoMundo: return new[] { "texto", "cor", "numero", "posicao" };
            case Passo.Tipo.TocarSom: return new[] { "texto", "numero" };
            case Passo.Tipo.MudarCor: return new[] { "alvo", "cor" };
            case Passo.Tipo.MudarSprite: return new[] { "alvo", "sprite" };
            case Passo.Tipo.Ativar:
            case Passo.Tipo.Desativar:
            case Passo.Tipo.SumirComFumaca: return new[] { "alvo" };
            case Passo.Tipo.Fumaca: return new[] { "alvo", "posicao" };
            case Passo.Tipo.Posicionar: return new[] { "alvo", "referencia", "posicao", "rotacao" };
            case Passo.Tipo.Coracoes: return new[] { "alvo", "numero" };
            case Passo.Tipo.TravarArena: return new[] { "arena", "posicao" };
            case Passo.Tipo.ComecarChefe: return new[] { "chefe" };
            case Passo.Tipo.Esperar: return new[] { "numero" };
            case Passo.Tipo.ChamarEvento: return new[] { "evento" };
            default: return new string[0];
        }
    }

    static string Rotulo(Passo.Tipo t, string campo)
    {
        if (campo == "numero")
            return t == Passo.Tipo.TocarSom ? "Tom" : t == Passo.Tipo.Esperar ? "Segundos" : t == Passo.Tipo.Coracoes ? "Quantidade" : "Tamanho";
        if (campo == "texto") return t == Passo.Tipo.TocarSom ? "Som" : "Texto";
        if (campo == "posicao") return t == Passo.Tipo.TravarArena ? "Posição da câmera" : t == Passo.Tipo.Fumaca ? "Deslocamento" : "Posição";
        if (campo == "arena") return "X mín / X máx";
        return ObjectNames.NicifyVariableName(campo);
    }

    static string Resumo(SerializedProperty p, Passo.Tipo t)
    {
        var falas = p.FindPropertyRelative("falas");
        if ((t == Passo.Tipo.Falar || t == Passo.Tipo.Dica) && falas.arraySize > 0)
        {
            var f = falas.GetArrayElementAtIndex(0);
            string txt = f.FindPropertyRelative("texto").stringValue;
            if (txt.Length > 40) txt = txt.Substring(0, 40) + "...";
            return f.FindPropertyRelative("quem").stringValue + ": " + txt + (falas.arraySize > 1 ? "  (+" + (falas.arraySize - 1) + ")" : "");
        }
        var alvo = p.FindPropertyRelative("alvo").objectReferenceValue;
        if (alvo != null) return alvo.name;
        var texto = p.FindPropertyRelative("texto").stringValue;
        return texto ?? "";
    }

    public override float GetPropertyHeight(SerializedProperty p, GUIContent label)
    {
        float h = EditorGUIUtility.singleLineHeight + 2f;
        if (!p.isExpanded) return h;
        h += EditorGUIUtility.singleLineHeight + 2f;
        var t = (Passo.Tipo)p.FindPropertyRelative("tipo").enumValueIndex;
        foreach (var c in Campos(t)) h += EditorGUI.GetPropertyHeight(p.FindPropertyRelative(c), true) + 2f;
        return h;
    }

    public override void OnGUI(Rect r, SerializedProperty p, GUIContent label)
    {
        EditorGUI.BeginProperty(r, label, p);
        var tipo = p.FindPropertyRelative("tipo");
        var t = (Passo.Tipo)tipo.enumValueIndex;
        var linha = new Rect(r.x, r.y, r.width, EditorGUIUtility.singleLineHeight);
        p.isExpanded = EditorGUI.Foldout(linha, p.isExpanded, ObjectNames.NicifyVariableName(t.ToString()) + "   " + Resumo(p, t), true);
        if (p.isExpanded)
        {
            EditorGUI.indentLevel++;
            linha.y += linha.height + 2f;
            EditorGUI.PropertyField(linha, tipo);
            linha.y += linha.height + 2f;
            foreach (var c in Campos(t))
            {
                var sp = p.FindPropertyRelative(c);
                float h = EditorGUI.GetPropertyHeight(sp, true);
                EditorGUI.PropertyField(new Rect(linha.x, linha.y, linha.width, h), sp, new GUIContent(Rotulo(t, c)), true);
                linha.y += h + 2f;
            }
            EditorGUI.indentLevel--;
        }
        EditorGUI.EndProperty();
    }
}
