using Triforge.Api;

namespace TriforgeEspanol;

/// <summary>
/// Mod de traducción al español para The Legend of Zelda: A Link to the Past en Triforge.
/// - Carga y recarga en caliente los 396 diálogos desde Data/spanish.json.
/// - Añade los signos de apertura españoles (¡ y ¿) cuando la ROM no los incluye.
/// - Evita la colisión de letras acentuadas (en especial 'é') con códigos de comando
///   en la ROM europea en inglés (en / eu), donde 'é' ocupa el índice 0x67 ([NextPic]).
/// - Traduce las leyendas de las 16 escenas de los créditos finales.
/// </summary>
public sealed class TriforgeEspanolMod : Mod
{
    public override string Id => "TriforgeEspanol";
    public override string Name => "Traducción al Español";
    public override Version Version => new(1, 0, 3);
    public override string Author => "Gabriel160805";
    public override string Description => "Traducción al español de diálogos y créditos finales, basada en el trabajo de DSkywalk (github.com/DSkywalk/trazel).";
    public override string Website => "https://github.com/Gabriel160805/TriforgeEspanol";

    private enum AccentMark { Acute, Grave, Circumflex, Diaeresis, Cedilla }

    // En la ROM europea en inglés (en / eu), Triforge usa formato original (comandos desde 0x67)
    // pero el alfabeto 'en' tiene letras de 0x67 a 0x6F:
    //   0x67 'é' -> colisiona con [NextPic]
    //   0x68 'ê' -> colisiona con [Choose]
    //   0x69 'à' -> colisiona con [Item]
    //   0x6A 'ù' -> colisiona con [Name]
    //   0x6B 'ç' -> colisiona con [Window]
    //   0x6C 'Ä' -> colisiona con [Number]
    //   0x6D 'Ö' -> colisiona con [Position]
    //   0x6E 'Ü' -> colisiona con [ScrollSpd]
    //   0x6F 'ä' -> colisiona con [Selchg]
    // Al registrar glifos equivalentes en el área privada Unicode (U+E001..U+E009) y sustituirlos
    // en Text.Showing, Triforge los envía por ExtFont y nunca colisionan con los comandos.
    private static readonly (char Orig, char Safe, char Base, AccentMark Mark)[] CollidingEnChars =
    {
        ('é', '\uE001', 'e', AccentMark.Acute),
        ('ê', '\uE002', 'e', AccentMark.Circumflex),
        ('à', '\uE003', 'a', AccentMark.Grave),
        ('ù', '\uE004', 'u', AccentMark.Grave),
        ('ç', '\uE005', 'c', AccentMark.Cedilla),
        ('Ä', '\uE006', 'A', AccentMark.Diaeresis),
        ('Ö', '\uE007', 'O', AccentMark.Diaeresis),
        ('Ü', '\uE008', 'U', AccentMark.Diaeresis),
        ('ä', '\uE009', 'a', AccentMark.Diaeresis),
    };

    private bool _remapCollidingChars;

    public override void LoadServer(ModServer server) { }

    public override void Load(ModContext context)
    {
        Log($"Edición detectada: {Game.Edition.Name} (Code={Game.Edition.Code}, Language={Game.Edition.Language})");

        RegisterSpanishPunctuation();

        // Solo es necesario en la ROM europea en inglés (en / eu), donde 0x67..0x6F chocan con comandos.
        _remapCollidingChars = string.Equals(Game.Edition.Language, "en", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(Game.Edition.Code, "eu", StringComparison.OrdinalIgnoreCase);

        if (_remapCollidingChars)
        {
            RegisterSafeAccentedGlyphs();
            Game.Events.Text.Showing.Subscribe(OnTextShowing);
            Log("Protección activa para 'é' (y otros acentos 0x67-0x6F) en ROM europea.");
        }

        TranslateEndingCaptions();
        TranslateTouchOnlyEngineTexts();

        Log("Traducción al español cargada.");
    }

    // Estas 11 claves solo existen en dispositivos táctiles (Android); aplicarlas con Find()
    // evita los avisos "no engine text" en Windows/escritorio sin perder la traducción táctil.
    private static void TranslateTouchOnlyEngineTexts()
    {
        (string Key, string Text)[] touchTexts =
        {
            ("options.tab.TOUCH", "TÁCTIL"),
            ("options.VIDEO.Orientation.label", "Orientación de pantalla"),
            ("options.VIDEO.SecondScreen.label", "Pantalla inferior"),
            ("options.VIDEO.HudOnPanel.label", "Mostrar el HUD en"),
            ("options.TOUCH.TouchButtons.label", "Botones en pantalla"),
            ("options.TOUCH.TouchOpacity.label", "Opacidad"),
            ("options.TOUCH.TouchSize.label", "Tamaño de botones"),
            ("options.TOUCH.TouchLayout.label", "Mover botones"),
            ("options.TOUCH.TouchFollow.label", "Cruceta bajo el pulgar"),
            ("options.TOUCH.TouchVibration.label", "Vibración"),
            ("options.TOUCH.TouchFast.label", "Botón de avance rápido"),
        };

        foreach (var (key, text) in touchTexts)
        {
            if (Game.Texts.Engine.Find(key) is { } entry)
                entry.Text = text;
        }
    }

    private void OnTextShowing(MessageShowingArgs e)
    {
        if (!_remapCollidingChars || string.IsNullOrEmpty(e.Text))
            return;

        string text = e.Text;
        bool changed = false;
        foreach (var (orig, safe, _, _) in CollidingEnChars)
        {
            if (text.IndexOf(orig) >= 0)
            {
                text = text.Replace(orig, safe);
                changed = true;
            }
        }

        if (changed)
            e.Text = text;
    }

    private void RegisterSpanishPunctuation()
    {
        if (!Game.Graphics.Font.HasLetter('¡'))
            AddRotated180Glyph('¡', '!', shiftDown: 2);

        if (!Game.Graphics.Font.HasLetter('¿'))
            AddRotated180Glyph('¿', '?', shiftDown: 2);
    }

    private void RegisterSafeAccentedGlyphs()
    {
        foreach (var (_, safe, baseChar, mark) in CollidingEnChars)
            AddAccentedGlyph(safe, baseChar, mark);
    }

    private int ExactWidth(char ch, int fallbackRight)
    {
        int w = Game.Graphics.Font.Picture(ch.ToString()).Width;
        if (w >= 1 && w <= 8)
            return w;
        return Math.Clamp(fallbackRight + 1, 3, 8);
    }

    /// <summary>
    /// Toma un carácter existente de la fuente del juego (8x16, valores 0-3),
    /// lo rota 180° (invierte vertical y horizontalmente) dentro de su propio contorno
    /// y lo registra como un glifo nuevo. Esto es clave para '¿', cuya curva debe
    /// abrir hacia la derecha igual que en la tipografía española real.
    /// </summary>
    private void AddRotated180Glyph(char target, char source, int shiftDown)
    {
        byte[] src = Game.Graphics.Font.Letter(source);
        if (src == null || src.Length != 8 * 16)
            return;

        int top = 16, bottom = -1, left = 8, right = -1;
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                if (src[y * 8 + x] != 0)
                {
                    if (y < top) top = y;
                    if (y > bottom) bottom = y;
                    if (x < left) left = x;
                    if (x > right) right = x;
                }
            }
        }

        if (bottom < 0)
            return;

        byte[] dst = new byte[8 * 16];
        int height = bottom - top + 1;
        int glyphW = right - left + 1;
        int dstTop = Math.Clamp(top + shiftDown, 0, 16 - height);

        for (int dy = 0; dy < height; dy++)
        {
            int sy = bottom - dy;
            int ty = dstTop + dy;
            for (int dx = 0; dx < glyphW; dx++)
            {
                int sx = right - dx;
                int tx = left + dx;
                dst[ty * 8 + tx] = src[sy * 8 + sx];
            }
        }

        int width = ExactWidth(source, right);
        Game.Graphics.Font.Add(target, dst, width);
        Log($"Glifo '{target}' generado rotando 180° '{source}' (ancho {width}).");
    }

    /// <summary>
    /// Genera un glifo acentuado a partir de la letra base del juego siguiendo exactamente
    /// la misma regla de contorno, relleno y posición que usa Triforge (TextRegistry.Font.cs),
    /// de modo que 'é' luce idéntico a 'á', 'í', 'ó', 'ú' y 'ñ'.
    /// </summary>
    private void AddAccentedGlyph(char target, char baseChar, AccentMark mark)
    {
        byte[] src = Game.Graphics.Font.Letter(baseChar);
        if (src == null || src.Length != 8 * 16)
            return;

        var px = (byte[])src.Clone();

        int[] count = new int[4];
        foreach (byte v in px)
            count[v & 3]++;

        int outline = count[1] >= count[2] && count[1] >= count[3] ? 1 : count[2] >= count[3] ? 2 : 3;
        int fill = 1;
        for (int v = 1, best = -1; v < 4; v++)
        {
            if (v != outline && count[v] > best)
            {
                best = count[v];
                fill = v;
            }
        }

        int top = 16, bottom = -1, right = -1;
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                if (px[y * 8 + x] != 0)
                {
                    if (y < top) top = y;
                    if (y > bottom) bottom = y;
                    if (x > right) right = x;
                }
            }
        }

        if (bottom < 0)
            return;

        if (mark != AccentMark.Cedilla && top < 4 && bottom + (4 - top) < 16)
        {
            int shift = Math.Min(4 - top, 15 - bottom);
            for (int y = 15; y >= 0; y--)
                for (int x = 0; x < 8; x++)
                    px[y * 8 + x] = y - shift >= 0 ? px[(y - shift) * 8 + x] : (byte)0;
            top += shift;
            bottom += shift;
        }

        int leftFill = 8, rightFill = -1;
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                if (px[y * 8 + x] == fill)
                {
                    if (x < leftFill) leftFill = x;
                    if (x > rightFill) rightFill = x;
                }
            }
        }

        int cx = rightFill >= 0 ? (leftFill + rightFill) / 2 : 3;
        int r = top - 2;
        var pts = new List<(int x, int y)>();
        switch (mark)
        {
            case AccentMark.Acute:
                pts.Add((cx, r));
                pts.Add((cx + 1, r - 1));
                break;
            case AccentMark.Grave:
                pts.Add((cx, r));
                pts.Add((cx - 1, r - 1));
                break;
            case AccentMark.Circumflex:
                pts.Add((cx - 1, r));
                pts.Add((cx, r - 1));
                pts.Add((cx + 1, r));
                break;
            case AccentMark.Diaeresis:
                pts.Add((cx - 1, r));
                pts.Add((cx + 1, r));
                break;
            case AccentMark.Cedilla:
                pts.Add((cx, bottom + 2));
                pts.Add((cx + 1, bottom + 3));
                break;
        }

        foreach (var (x, y) in pts)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int tx = x + dx, ty = y + dy;
                    if (tx >= 0 && tx < 8 && ty >= 0 && ty < 16 && px[ty * 8 + tx] == 0)
                        px[ty * 8 + tx] = (byte)outline;
                }
            }
        }

        foreach (var (x, y) in pts)
        {
            if (x >= 0 && x < 8 && y >= 0 && y < 16)
                px[y * 8 + x] = (byte)fill;
        }

        int width = ExactWidth(baseChar, right);
        Game.Graphics.Font.Add(target, px, width);
    }

    private static void TranslateEndingCaptions()
    {
        var credits = Game.Story.Credits;
        credits.SetCaption(CreditsScene.KingsReturn, "EL REY HA REGRESADO", "CASTILLO DE HYRULE");
        credits.SetCaption(CreditsScene.LoyalSage, "EL LEAL SACERDOTE", "SANTUARIO");
        credits.SetCaption(CreditsScene.SahasrahlasHomecoming, "SAHASRAHLA VUELVE A CASA", "PUEBLO KAKARIKO");
        credits.SetCaption(CreditsScene.VulturesRuleTheDesert, "LOS BUITRES RIGEN EL DESIERTO", "PALACIO DEL DESIERTO");
        credits.SetCaption(CreditsScene.BullyMakesAFriend, "EL ABUSON HACE UN AMIGO", "TORRE DE LA MONTANA");
        credits.SetCaption(CreditsScene.UncleRecovers, "TU TIO SE HA RECUPERADO", "NUESTRO HOGAR");
        credits.SetCaption(CreditsScene.FlippersForSale, "SE VENDEN ALETAS", "CASCADA DE LOS ZORA");
        credits.SetCaption(CreditsScene.WitchAndAssistant, "LA BRUJA Y SU APRENDIZ", "TIENDA DE POCIONES");
        credits.SetCaption(CreditsScene.TwinLumberjacks, "LOS GEMELOS LENADORES", "CABANA DEL BOSQUE");
        credits.SetCaption(CreditsScene.FluteBoyPlaysAgain, "LA OCARINA VUELVE A SONAR", "EL CLARO ENCANTADO");
        credits.SetCaption(CreditsScene.QueenOfFaeries, "VENUS. REINA DE LAS HADAS", "POZO DE LOS DESEOS");
        credits.SetCaption(CreditsScene.DwarvenSwordsmiths, "LOS ENANOS HERREROS", "FRAGUA");
        credits.SetCaption(CreditsScene.BugCatchingKid, "EL PEQUENO CAZABICHEJOS", "PUEBLO KAKARIKO");
        credits.SetCaption(CreditsScene.LostOldMan, "EL DESPISTADO ERMITANO", "MONTANA DE LA MUERTE");
        credits.SetCaption(CreditsScene.ForestThief, "EL BANDIDO DEL BOSQUE", "BOSQUE PERDIDO");
        credits.SetCaption(CreditsScene.MasterSwordSleeps, "Y LA ESPADA MAESTRA\nVUELVE A DESCANSAR...", "PARA SIEMPRE!");
    }
}
