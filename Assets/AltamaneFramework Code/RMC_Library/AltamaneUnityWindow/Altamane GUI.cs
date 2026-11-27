using UnityEngine;
using UnityEditor;


// --- <Unity GUI API> ---

// ====================
// Tipografía
// ====================

// font (Font): Asigna una fuente tipográfica.
// Ejemplo: font = Resources.GetBuiltinResource<Font>("Arial.ttf")

// fontSize (int): Establece el tamaño de la letra.
// Ejemplo: fontSize = 20

// fontStyle (FontStyle): Establece el estilo de la fuente.
// Valores: FontStyle.Normal, FontStyle.Bold, FontStyle.Italic, FontStyle.BoldAndItalic
// Ejemplo: fontStyle = FontStyle.Bold

// alignment (TextAnchor): Establece la alineación del texto.
// Valores: TextAnchor.UpperLeft, UpperCenter, UpperRight,
//          TextAnchor.MiddleLeft, MiddleCenter, MiddleRight,
//          TextAnchor.LowerLeft, LowerCenter, LowerRight
// Ejemplo: alignment = TextAnchor.MiddleCenter

// wordWrap (bool): Permite que el texto salte automáticamente de línea.
// Ejemplo: wordWrap = true

// richText (bool): Permite interpretar etiquetas de texto enriquecido.
// Etiquetas: <b>negrita</b>, <i>cursiva</i>, <size=20>tamaño</size>,
//            <color=red>color</color>
// Ejemplo: richText = true
// Uso: "<b><color=red>Texto destacado</color></b>"

// clipping (TextClipping): Determina cómo se muestra el texto que excede el espacio disponible.
// Valores: TextClipping.Overflow, TextClipping.Clip
// Ejemplo: clipping = TextClipping.Clip

// contentOffset (Vector2): Desplaza el contenido respecto a su posición original.
// Ejemplo: contentOffset = new Vector2(5, 5)


// ====================
// Dimensiones y espaciado
// ====================

// fixedWidth (float): Establece un ancho fijo para el elemento.
// Ejemplo: fixedWidth = 200f

// fixedHeight (float): Establece una altura fija para el elemento.
// Ejemplo: fixedHeight = 50f

// margin (RectOffset): Define el espacio exterior del elemento.
// Orden de parámetros: izquierda, derecha, superior, inferior.
// Ejemplo: margin = new RectOffset(10, 10, 5, 5)

// padding (RectOffset): Define el espacio interior entre el contenido y los límites del elemento.
// Orden de parámetros: izquierda, derecha, superior, inferior.
// Ejemplo: padding = new RectOffset(10, 10, 5, 5)

// stretchWidth (bool): Permite que el elemento se expanda horizontalmente.
// Ejemplo: stretchWidth = true

// stretchHeight (bool): Permite que el elemento se expanda verticalmente.
// Ejemplo: stretchHeight = true

// border (RectOffset): Define las dimensiones de los bordes utilizados para dibujar el fondo.
// Orden de parámetros: izquierda, derecha, superior, inferior.
// Ejemplo: border = new RectOffset(5, 5, 5, 5)


// ====================
// Estados visuales (GUIStyle)
// ====================

// normal (GUIStyleState): Define la apariencia predeterminada.
// Ejemplo: normal.textColor = Color.white

// hover (GUIStyleState): Define la apariencia cuando el cursor está encima.
// Ejemplo: hover.textColor = Color.yellow

// active (GUIStyleState): Define la apariencia mientras el elemento está siendo presionado.
// Ejemplo: active.textColor = Color.green

// focused (GUIStyleState): Define la apariencia cuando el elemento tiene el foco.
// Ejemplo: focused.textColor = Color.cyan

// onNormal (GUIStyleState): Define la apariencia predeterminada cuando el control está activado.
// Ejemplo: onNormal.textColor = Color.white

// onHover (GUIStyleState): Define la apariencia al pasar el cursor sobre un control activado.
// Ejemplo: onHover.textColor = Color.yellow

// onActive (GUIStyleState): Define la apariencia al presionar un control activado.
// Ejemplo: onActive.textColor = Color.green

// onFocused (GUIStyleState): Define la apariencia cuando un control activado tiene el foco.
// Ejemplo: onFocused.textColor = Color.cyan


// ====================
// Estados visuales (GUIStyleState)
// ====================

// textColor (Color): Establece el color del texto.
// Ejemplo: normal.textColor = Color.white

// background (Texture2D): Asigna una textura como fondo del estado visual.
// Ejemplo: normal.background = textura

// scaledBackgrounds (Texture2D[]): Asigna texturas de fondo para diferentes escalas de pantalla.
// Ejemplo: normal.scaledBackgrounds = new Texture2D[] { textura }


// ====================
// Contenido y posición
// ====================

// imagePosition (ImagePosition): Determina la posición de una imagen respecto al texto.
// Valores: ImagePosition.ImageLeft, ImagePosition.ImageAbove,
//          ImagePosition.ImageOnly, ImagePosition.TextOnly
// Ejemplo: imagePosition = ImagePosition.ImageLeft

// overflow (RectOffset): Define cuánto puede extenderse el elemento fuera de sus límites habituales.
// Orden de parámetros: izquierda, derecha, superior, inferior.
// Ejemplo: overflow = new RectOffset(5, 5, 5, 5)


// --- Endif ---


namespace AltamaneFramework.UnityEditor.GUI
{
    public class Altamane_UI
    {
        public static GUIStyle AltameneBox_Tile = new GUIStyle(EditorStyles.foldoutHeader)
        {
            fontSize = 28, 
            fontStyle = FontStyle.Italic,
            richText = true,
            alignment = TextAnchor.UpperCenter
        };
        public static GUIStyle AltamaneBox_Help = new GUIStyle(EditorStyles.helpBox)
        {
            fontSize = 18,
            fontStyle = FontStyle.Italic,
            alignment = TextAnchor.UpperCenter
        };
        
    }
}