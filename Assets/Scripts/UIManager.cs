using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_InputField InputMSG;
    public TMP_InputField input_IngresoNumero;
    public TextMeshProUGUI txtMensaje;
    public TextMeshProUGUI txtCuadradoNumeroIngresado;
    public int numeroIngresado;

    void Start()
    {
        txtMensaje.gameObject.SetActive(false);
        txtCuadradoNumeroIngresado.gameObject.SetActive(false);
    }

    public void ShowMSG() {
        txtMensaje.text = InputMSG.text;
        txtMensaje.gameObject.SetActive(true);
        numeroIngresado = int.Parse(input_IngresoNumero.text);
        txtCuadradoNumeroIngresado.text = (numeroIngresado * numeroIngresado).ToString();
        txtCuadradoNumeroIngresado.gameObject.SetActive(true);
    }
}
