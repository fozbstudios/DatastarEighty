using System.Text;

using System.Text.Json;
using Eighty;
namespace EightyDatastar;

public static class DataStarEighty
{
    /// <summary>
    /// Modifiers which control how casing is transformed.
    /// </summary>
    public enum CaseModifier
    {
        /// <summary>
        /// Uses kebab-case (default): my-class
        /// </summary>
        Kebab,

        /// <summary>
        /// Uses camelCase: myClass
        /// </summary>
        Camel,

        /// <summary>
        /// Uses snake_case: my_class
        /// </summary>
        Snake,

        /// <summary>
        /// Uses PascalCase: MyClass
        /// </summary>
        Pascal
    }

    private static string ToCaseString(this CaseModifier? modifier)
    {
        var modifierSuffix = modifier switch
        {
            null => "",
            CaseModifier.Camel => "__case.camel",
            CaseModifier.Kebab => "__case.kebab",
            CaseModifier.Snake => "__case.snake",
            CaseModifier.Pascal => "__case.pascal",
            _ => throw new InvalidOperationException("Unknown DataStar case modifier")
        };

        return modifierSuffix;
    }

    /// <summary>
    /// Sets the value of any HTML attribute to an expression, and keeps it in sync.
    /// </summary>
    /// <param name="attributeName">attribute to set</param>
    /// <param name="expression">expression to sync with</param>
    /// <returns>A DataStar data-attr attribute which sets 1 HTML attribute</returns>
    /// <example><div data-attr:aria-label="$foo"></div></example>
    public static Attr Attr(string attributeName, string expression)
    {
        return new Attr($"data-attr:{attributeName}", expression);
    }

    /// <summary>
    /// Sets the value of HTML attribute to expressions, and keeps them in sync.
    /// </summary>
    /// <param name="attributes">tuples of attributes to set and DataStar expressions to sync with</param>
    /// <returns>A DataStar data-attr attribute which sets multiple HTML attributes</returns>
    /// <example><div data-attr="{'aria-label': $foo, disabled: $bar}"></div></example>
    public static Attr Attr(Dictionary<string, string> attributes)
    {
        return new Attr($"data-attr=", JsonSerializer.Serialize(attributes));
    }

    /// <summary>
    /// Creates a signal (if one doesn’t already exist) and sets up two-way data binding
    /// between it and an element’s value.
    /// </summary>
    /// <param name="signalName">The signal to bind to</param>
    /// <returns>A DataStar data-bind attribute</returns>
    /// <example><input data-bind:foo /></example>
    public static Attr Bind(string signalName)
    {
        return new Attr($"data-bind:{signalName}");
    }

    /// <summary>
    /// Adds or removes a single CSS class based on an expression.
    /// </summary>
    /// <param name="className">The class to add or remove</param>
    /// <param name="expression">The expression which controls whether the class is applied</param>
    /// <param name="modifier">Optional modifier which controls class name casing</param>
    /// <returns>A DataStar data-class attribute</returns>
    /// <example><div data-class:font-bold="$foo == 'strong'"></div></example>
    public static Attr Class(
        string className,
        string expression,
        CaseModifier? modifier = null)
    {
        return new Attr($"data-class:{className}{modifier.ToCaseString()}", expression);
    }

    /// <summary>
    /// Adds or removes multiple CSS classes based on expressions.
    /// </summary>
    /// <param name="classes">
    /// A dictionary where the keys are class names and the values are expressions
    /// which control whether each class is applied.
    /// </param>
    /// <returns>A DataStar data-class attribute</returns>
    /// <example>
    /// <div data-class="{success: $foo != '', 'font-bold': $foo == 'strong'}"></div>
    /// </example>
    /// test case modifier later
    public static Attr Class(Dictionary<string, string> classes, CaseModifier? caseModifier = null)
    {
        return new Attr($"data-class{caseModifier.ToCaseString()}=", JsonSerializer.Serialize(classes));
    }

    /// <summary>
    /// Creates a computed signal based on an expression.
    /// The computed signal is read-only and automatically updates
    /// when any signals used in the expression change.
    /// </summary>
    /// <param name="signalName">The name of the computed signal</param>
    /// <param name="expression">The expression used to compute the signal value</param>
    /// <param name="modifier">Optional modifier which controls signal name casing</param>
    /// <returns>A DataStar data-computed attribute</returns>
    /// <example><div data-computed:foo="$bar + $baz"></div></example>
    public static Attr Computed(
        string signalName,
        string expression,
        CaseModifier? modifier = null)
    {
        return new Attr($"data-computed:{signalName}{modifier.ToCaseString()}", expression);
    }

    /// <summary>
    /// Creates multiple computed signals based on expressions.
    /// </summary>
    /// <param name="signals">
    /// A dictionary where the keys are signal names and the values are expressions
    /// or callables that return a reactive value.
    /// </param>
    /// <param name="modifier">Optional modifier which controls signal name casing</param>
    /// <returns>A DataStar data-computed attribute</returns>
    /// <example>
    /// <div data-computed="{foo: () => $bar + $baz}"></div>
    /// </example>
    public static Attr Computed(
        Dictionary<string, string> signals,
        CaseModifier? modifier = null)
    {
        return new Attr($"data-computed{modifier.ToCaseString()}=", JsonSerializer.Serialize(signals));
    }

    /// <summary>
    /// Executes an expression on page load and whenever any signals
    /// in the expression change. This is useful for performing side effects
    /// such as updating other signals, making requests, or manipulating the DOM.
    /// </summary>
    /// <param name="expression">The expression to execute</param>
    /// <returns>A DataStar data-effect attribute</returns>
    /// <example><div data-effect="$foo = $bar + $baz"></div></example>
    public static Attr Effect(string expression)
    {
        return new Attr("data-effect=", expression);
    }

    /// <summary>
    /// Tells Datastar to ignore an element during DOM processing.
    /// By default, the element and all of its descendants are ignored.
    /// </summary>
    /// <param name="self">
    /// When true, only the element itself is ignored; descendants are still processed.
    /// </param>
    /// <returns>A DataStar data-ignore attribute</returns>
    /// <example>
    /// <div data-ignore></div>
    /// <div data-ignore__self></div>
    /// </example>
    public static Attr Ignore(bool self = false)
    {
        return self
            ? new Attr("data-ignore__self")
            : new Attr("data-ignore");
    }

    /// <summary>
    /// Tells the PatchElements watcher to skip processing an element and its children
    /// when morphing elements.
    /// </summary>
    /// <returns>A DataStar data-ignore-morph attribute</returns>
    /// <example>
    /// <div data-ignore-morph></div>
    /// </example>
    public static Attr IgnoreMorph()
    {
        return new Attr("data-ignore-morph");
    }

    /// <summary>
    /// Creates a signal and sets its value to true while a fetch request is in flight, otherwise false.
    /// This signal can be used to show a loading indicator, disable a button, or similar.
    /// </summary>
    /// <param name="signalName">The name of the indicator signal</param>
    /// <param name="modifier">Optional modifier which controls signal name casing</param>
    /// <returns>A DataStar data-indicator attribute</returns>
    /// <example>
    /// <button data-indicator:fetching></button>
    /// <button data-indicator:fetching__case.kebab></button>
    /// </example>
    public static Attr Indicator(string signalName, CaseModifier? modifier = null)
    {
        return new Attr($"data-indicator:{signalName}{modifier.ToCaseString()}");
    }

    /// <summary>
    /// Runs an expression when the attribute is initialized. This can happen on page load,
    /// when an element is patched into the DOM, or when the attribute is modified.
    /// </summary>
    /// <param name="expression">The expression to execute on initialization</param>
    /// <param name="wrapInViewTransition">
    /// When true, wraps the expression in document.startViewTransition() if supported
    /// </param>
    /// <param name="milliseconds">Optional delay in milliseconds</param>
    /// <param name="seconds">Optional delay in seconds</param>
    /// <returns>A DataStar data-init attribute</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if both milliseconds and seconds are provided
    /// </exception>
    /// <example>
    /// <div data-init="$count = 1"></div>
    /// <div data-init__delay.500ms="$count = 1"></div>
    /// <div data-init__viewtransition="$count = 1"></div>
    /// </example>
    public static Attr Init(
        string expression,
        bool wrapInViewTransition = false,
        ulong milliseconds = 0,
        ulong seconds = 0)
    {
        if (milliseconds > 0 && seconds > 0)
            throw new InvalidOperationException("Cannot define both milliseconds and seconds for delay.");
        
        var modifier = "";

        if (wrapInViewTransition)
            modifier += "__viewtransition";

        if (milliseconds > 0)
            modifier += $"__delay.{milliseconds}ms";
        else if (seconds > 0)
            modifier += $"__delay.{seconds}s";

        return new Attr($"data-init{modifier}=", expression);
    }

    /// <summary>
    /// Sets the text content of an element to a reactive JSON stringified version of signals.
    /// Useful for debugging or inspecting reactive signals in the DOM.
    /// </summary>
    /// <param name="include">
    /// Optional regular expression string to include signals matching a pattern
    /// </param>
    /// <param name="exclude">
    /// Optional regular expression string to exclude signals matching a pattern
    /// </param>
    /// <param name="terse">When true, outputs a compact JSON format without extra whitespace</param>
    /// <returns>A DataStar data-json-signals attribute</returns>
    /// <example>
    /// <pre data-json-signals></pre>
    /// <pre data-json-signals="{\"include\": \"/user/\"}"></pre>
    /// <pre data-json-signals="{\"exclude\": \"/temp$/\"}"></pre>
    /// <pre data-json-signals__terse="{\"include\": \"/counter/\"}"></pre>
    /// </example>
    public static Attr JsonSignals(string include = "", string exclude = "", bool terse = false)
    {
        var modifier = terse ? "__terse" : "";
        var attrName = $"data-json-signals{modifier}";

        if (string.IsNullOrEmpty(include) && string.IsNullOrEmpty(exclude))
            return new Attr(attrName);

        var sb = new StringBuilder();
        sb.Append('{');

        if (!string.IsNullOrEmpty(include))
            sb.Append($"\"include\":\"{include}\"");

        if (!string.IsNullOrEmpty(exclude))
        {
            if (!string.IsNullOrEmpty(include))
                sb.Append(','); // comma between keys if both exist

            sb.Append($"\"exclude\":\"{exclude}\"");
        }

        sb.Append('}');

        return new Attr($"{attrName}=", sb.ToString());
    }

    /// <summary>
    /// Attaches an event listener to an element, executing an expression whenever the event is triggered.
    /// Supports modifiers like once, passive, capture, debounce, throttle, view transition, window, outside, prevent, stop, and case conversion.
    /// </summary>
    /// <param name="eventName">The event name (e.g., "click", "submit", "my-event")</param>
    /// <param name="expression">The expression to execute when the event is triggered</param>
    /// <param name="caseModifier">Optional case modifier for custom events</param>
    /// <param name="once">Only trigger the event listener once</param>
    /// <param name="passive">Do not call preventDefault on the event listener</param>
    /// <param name="capture">Use a capture event listener</param>
    /// <param name="delayMs">Optional delay in milliseconds</param>
    /// <param name="delayS">Optional delay in seconds</param>
    /// <param name="debounceMs">Optional debounce in milliseconds</param>
    /// <param name="debounceS">Optional debounce in seconds</param>
    /// <param name="debounceLeading">Debounce with leading edge</param>
    /// <param name="debounceNoTrailing">Debounce without trailing edge</param>
    /// <param name="throttleMs">Optional throttle in milliseconds</param>
    /// <param name="throttleS">Optional throttle in seconds</param>
    /// <param name="throttleNoLeading">Throttle without leading edge</param>
    /// <param name="throttleTrailing">Throttle with trailing edge</param>
    /// <param name="viewTransition">Wraps the expression in document.startViewTransition() if true</param>
    /// <param name="windowTarget">Attaches the event listener to the window element</param>
    /// <param name="outside">Triggers when the event is outside the element</param>
    /// <param name="prevent">Calls preventDefault on the event listener</param>
    /// <param name="stop">Calls stopPropagation on the event listener</param>
    /// <returns>A DataStar data-on attribute</returns>
    /// <exception cref="InvalidOperationException">Thrown if both ms and s values are provided for delay, debounce, or throttle</exception>
    /// <example>
    /// <button data-on:click="$foo = ''"></button>
    /// <button data-on:click__window__debounce.500ms.leading="$foo = ''"></button>
    /// <div data-on:my-event__case.camel="$foo = ''"></div>
    /// </example>
    public static Attr On(
        string eventName,
        string expression,
        CaseModifier? caseModifier = null,
        bool once = false,
        bool passive = false,
        bool capture = false,
        ulong delayMs = 0,
        ulong delayS = 0,
        ulong debounceMs = 0,
        ulong debounceS = 0,
        bool debounceLeading = false,
        bool debounceNoTrailing = false,
        ulong throttleMs = 0,
        ulong throttleS = 0,
        bool throttleNoLeading = false,
        bool throttleTrailing = false,
        bool viewTransition = false,
        bool windowTarget = false,
        bool outside = false,
        bool prevent = false,
        bool stop = false
    )
    {
        // Validate exclusive timing arguments
        if (delayMs > 0 && delayS > 0)
            throw new InvalidOperationException("Only one of delayMs or delayS can be defined.");
        if (debounceMs > 0 && debounceS > 0)
            throw new InvalidOperationException("Only one of debounceMs or debounceS can be defined.");
        if (throttleMs > 0 && throttleS > 0)
            throw new InvalidOperationException("Only one of throttleMs or throttleS can be defined.");
        var sb = new StringBuilder();
        sb.Append($"data-on:{eventName}");

        // Case modifier
        if (caseModifier.HasValue)
            sb.Append($"__case.{caseModifier.ToCaseString().ToLower()}");

        // Boolean flags
        if (once) sb.Append("__once");
        if (passive) sb.Append("__passive");
        if (capture) sb.Append("__capture");

        // Delay
        if (delayMs > 0) sb.Append($"__delay.{delayMs}ms");
        else if (delayS > 0) sb.Append($"__delay.{delayS}s");

        // Debounce
        if (debounceMs > 0) sb.Append($"__debounce.{debounceMs}ms");
        else if (debounceS > 0) sb.Append($"__debounce.{debounceS}s");

        if (debounceLeading) sb.Append(".leading");
        if (debounceNoTrailing) sb.Append(".notrailing");

        // Throttle
        if (throttleMs > 0) sb.Append($"__throttle.{throttleMs}ms");
        else if (throttleS > 0) sb.Append($"__throttle.{throttleS}s");

        if (throttleNoLeading) sb.Append(".noleading");
        if (throttleTrailing) sb.Append(".trailing");

        // Other boolean modifiers
        if (viewTransition) sb.Append("__viewtransition");
        if (windowTarget) sb.Append("__window");
        if (outside) sb.Append("__outside");
        if (prevent) sb.Append("__prevent");
        if (stop) sb.Append("__stop");

        sb.Append('=');
        sb.Append(expression);

        return new Attr(sb.ToString());
    }

    /// <summary>
    /// Runs an expression when the element intersects with the viewport.
    /// Supports modifiers for intersection behavior, threshold, delay, debounce, throttle, and view transition.
    /// </summary>
    /// <param name="expression">The expression to execute when the intersection occurs</param>
    /// <param name="once">Only ToCaseString the event once</param>
    /// <param name="exit">Only triggers when the element exits the viewport</param>
    /// <param name="half">Triggers when half of the element is visible</param>
    /// <param name="full">Triggers when the full element is visible</param>
    /// <param name="thresholdPercent">Optional threshold percent (0-100)</param>
    /// <param name="delayMs">Optional delay in milliseconds</param>
    /// <param name="delayS">Optional delay in seconds</param>
    /// <param name="debounceMs">Optional debounce in milliseconds</param>
    /// <param name="debounceS">Optional debounce in seconds</param>
    /// <param name="debounceLeading">Debounce with leading edge</param>
    /// <param name="debounceNoTrailing">Debounce without trailing edge</param>
    /// <param name="throttleMs">Optional throttle in milliseconds</param>
    /// <param name="throttleS">Optional throttle in seconds</param>
    /// <param name="throttleNoLeading">Throttle without leading edge</param>
    /// <param name="throttleTrailing">Throttle with trailing edge</param>
    /// <param name="viewTransition">Wraps the expression in document.startViewTransition() if true</param>
    /// <returns>A DataStar data-on-intersect attribute</returns>
    /// <exception cref="InvalidOperationException">Thrown if both ms and s values are provided for delay, debounce, or throttle</exception>
    /// <example>
    /// <div data-on-intersect="$intersected = true"></div>
    /// <div data-on-intersect__once__full="$fullyIntersected = true"></div>
    /// <div data-on-intersect__threshold.25="$quarterVisible = true"></div>
    /// </example>
    public static Attr OnIntersect(
        string expression,
        bool once = false,
        bool exit = false,
        bool half = false,
        bool full = false,
        double thresholdPercent = 0, // 0 means no threshold
        ulong delayMs = 0,
        ulong delayS = 0,
        ulong debounceMs = 0,
        ulong debounceS = 0,
        bool debounceLeading = false,
        bool debounceNoTrailing = false,
        ulong throttleMs = 0,
        ulong throttleS = 0,
        bool throttleNoLeading = false,
        bool throttleTrailing = false,
        bool viewTransition = false
    )
    {
        // Validate exclusive timing arguments
        if (delayMs > 0 && delayS > 0)
            throw new InvalidOperationException("Only one of delayMs or delayS can be defined.");
        if (debounceMs > 0 && debounceS > 0)
            throw new InvalidOperationException("Only one of debounceMs or debounceS can be defined.");
        if (throttleMs > 0 && throttleS > 0)
            throw new InvalidOperationException("Only one of throttleMs or throttleS can be defined.");

        var sb = new StringBuilder();
        sb.Append("data-on-intersect");

        // Intersection behavior
        if (once) sb.Append("__once");
        if (exit) sb.Append("__exit");
        if (half) sb.Append("__half");
        if (full) sb.Append("__full");

        // Threshold
        if (thresholdPercent > 0)
            sb.Append($"__threshold.{thresholdPercent}");

        // Delay
        if (delayMs > 0) sb.Append($"__delay.{delayMs}ms");
        else if (delayS > 0) sb.Append($"__delay.{delayS}s");

        // Debounce
        if (debounceMs > 0) sb.Append($"__debounce.{debounceMs}ms");
        else if (debounceS > 0) sb.Append($"__debounce.{debounceS}s");

        if (debounceLeading) sb.Append(".leading");
        if (debounceNoTrailing) sb.Append(".notrailing");

        // Throttle
        if (throttleMs > 0) sb.Append($"__throttle.{throttleMs}ms");
        else if (throttleS > 0) sb.Append($"__throttle.{throttleS}s");

        if (throttleNoLeading) sb.Append(".noleading");
        if (throttleTrailing) sb.Append(".trailing");

        // ViewTransition
        if (viewTransition) sb.Append("__viewtransition");

        sb.Append('=');
        sb.Append(expression);

        return new Attr(sb.ToString());
    }

    /// <summary>
    /// Runs an expression at a regular interval.
    /// Supports modifiers for duration, leading execution, and view transition.
    /// </summary>
    /// <param name="expression">The expression to execute on each interval</param>
    /// <param name="durationMs">Optional interval duration in milliseconds</param>
    /// <param name="durationS">Optional interval duration in seconds</param>
    /// <param name="leading">Execute the first interval immediately</param>
    /// <param name="viewTransition">Wraps the expression in document.startViewTransition() if true</param>
    /// <returns>A DataStar data-on-interval attribute</returns>
    /// <exception cref="InvalidOperationException">Thrown if both durationMs and durationS are defined</exception>
    /// <example>
    /// <div data-on-interval="$count++"></div>
    /// <div data-on-interval__duration.500ms="$count++"></div>
    /// <div data-on-interval__duration.1s__leading="$count++"></div>
    /// <div data-on-interval__duration.1s__viewtransition="$count++"></div>
    /// </example>
    public static Attr OnInterval(
        string expression,
        ulong durationMs = 0,
        ulong durationS = 0,
        bool leading = false,
        bool viewTransition = false
    )
    {
        if (durationMs > 0 && durationS > 0)
            throw new InvalidOperationException("Only one of durationMs or durationS can be defined.");

        var sb = new StringBuilder();
        sb.Append("data-on-interval");

        // Duration modifier
        if (durationMs > 0) sb.Append($"__duration.{durationMs}ms");
        else if (durationS > 0) sb.Append($"__duration.{durationS}s");

        // Boolean modifiers
        if (leading) sb.Append("__leading");
        if (viewTransition) sb.Append("__viewtransition");

        sb.Append('=');
        sb.Append(expression);

        return new Attr(sb.ToString());
    }

    /// <summary>
    /// Runs an expression whenever any signals are patched.
    /// Supports modifiers for delay, debounce, and throttle timing.
    /// </summary>
    /// <param name="expression">The expression to execute when a signal patch occurs</param>
    /// <param name="delayMs">Optional delay in milliseconds before executing</param>
    /// <param name="delayS">Optional delay in seconds before executing</param>
    /// <param name="debounceMs">Optional debounce in milliseconds</param>
    /// <param name="debounceS">Optional debounce in seconds</param>
    /// <param name="debounceLeading">Debounce with leading edge</param>
    /// <param name="debounceNoTrailing">Debounce without trailing edge</param>
    /// <param name="throttleMs">Optional throttle in milliseconds</param>
    /// <param name="throttleS">Optional throttle in seconds</param>
    /// <param name="throttleNoLeading">Throttle without leading edge</param>
    /// <param name="throttleTrailing">Throttle with trailing edge</param>
    /// <returns>A DataStar data-on-signal-patch attribute</returns>
    /// <exception cref="InvalidOperationException">Thrown if both ms and s values are provided for delay, debounce, or throttle</exception>
    /// <example>
    /// <div data-on-signal-patch="$foo = patch.value"></div>
    /// <div data-on-signal-patch__debounce.500ms="doSomething()"></div>
    /// <div data-on-signal-patch__throttle.1s.trailing="updateUI()"></div>
    /// </example>
    public static Attr OnSignalPatch(
        string expression,
        ulong delayMs = 0,
        ulong delayS = 0,
        ulong debounceMs = 0,
        ulong debounceS = 0,
        bool debounceLeading = false,
        bool debounceNoTrailing = false,
        ulong throttleMs = 0,
        ulong throttleS = 0,
        bool throttleNoLeading = false,
        bool throttleTrailing = false
    )
    {
        // Validate exclusive timing arguments
        if (delayMs > 0 && delayS > 0)
            throw new InvalidOperationException("Only one of delayMs or delayS can be defined.");
        if (debounceMs > 0 && debounceS > 0)
            throw new InvalidOperationException("Only one of debounceMs or debounceS can be defined.");
        if (throttleMs > 0 && throttleS > 0)
            throw new InvalidOperationException("Only one of throttleMs or throttleS can be defined.");

        var sb = new StringBuilder();
        sb.Append("data-on-signal-patch");

        // Delay
        if (delayMs > 0) sb.Append($"__delay.{delayMs}ms");
        else if (delayS > 0) sb.Append($"__delay.{delayS}s");

        // Debounce
        if (debounceMs > 0) sb.Append($"__debounce.{debounceMs}ms");
        else if (debounceS > 0) sb.Append($"__debounce.{debounceS}s");

        if (debounceLeading) sb.Append(".leading");
        if (debounceNoTrailing) sb.Append(".notrailing");

        // Throttle
        if (throttleMs > 0) sb.Append($"__throttle.{throttleMs}ms");
        else if (throttleS > 0) sb.Append($"__throttle.{throttleS}s");

        if (throttleNoLeading) sb.Append(".noleading");
        if (throttleTrailing) sb.Append(".trailing");

        sb.Append('=');
        sb.Append(expression);

        return new Attr(sb.ToString());
    }

    /// <summary>
    /// Filters which signals to watch when using the data-on-signal-patch attribute.
    /// Only signals matching the include regex and not matching the exclude regex will trigger the listener.
    /// </summary>
    /// <param name="include">Optional regex string to include matching signals</param>
    /// <param name="exclude">Optional regex string to exclude matching signals</param>
    /// <returns>A DataStar data-on-signal-patch-filter attribute</returns>
    /// <example>
    /// <!-- Only react to counter signal changes -->
    /// <div data-on-signal-patch-filter="{include: /^counter$/}"></div>
    ///
    /// <!-- React to all changes except those ending with "changes" -->
    /// <div data-on-signal-patch-filter="{exclude: /changes$/}"></div>
    ///
    /// <!-- Combine include and exclude filters -->
    /// <div data-on-signal-patch-filter="{include: /user/, exclude: /password/}"></div>
    /// </example>
    public static Attr OnSignalPatchFilter(string? include = null, string? exclude = null)
    {
        var sb = new StringBuilder();
        sb.Append("data-on-signal-patch-filter=");

        // Start object literal
        sb.Append('{');

        var partsAdded = false;

        if (!string.IsNullOrEmpty(include))
        {
            sb.Append($"include: {include}");
            partsAdded = true;
        }

        if (!string.IsNullOrEmpty(exclude))
        {
            if (partsAdded) sb.Append(", ");
            sb.Append($"exclude: {exclude}");
        }

        sb.Append('}');

        return new Attr(sb.ToString());
    }

    /// <summary>
    /// Preserves one or more attribute values when morphing DOM elements.
    /// The attribute names are joined with a space.
    /// </summary>
    /// <param name="attributes">The names of the attributes to preserve</param>
    /// <returns>A DataStar data-preserve-attr attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <details open data-preserve-attr="open">
    ///     <summary>Title</summary>
    ///     Content
    /// </details>
    ///
    /// <details open class="foo" data-preserve-attr="open class">
    ///     <summary>Title</summary>
    ///     Content
    /// </details>
    /// ]]>
    ///</example>
    public static Attr PreserveAttr(params string[] attributes)
    {
        if (attributes == null || attributes.Length == 0)
            throw new InvalidOperationException("At least one attribute name must be provided.");

        // Join multiple attributes with a space
        var value = string.Join(' ', attributes);

        return new Attr("data-preserve-attr", value);
    }

    /// <summary>
    /// Creates a new signal that references the element on which this attribute is placed.
    /// The signal can then be used to access the element directly.
    /// </summary>
    /// <param name="signalName">The name of the signal</param>
    /// <param name="modifier">Optional modifier controlling signal name casing</param>
    /// <returns>A DataStar data-ref attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <!-- Reference an element using key notation -->
    /// <div data-ref:foo></div>
    ///
    /// <!-- Reference an element using value notation -->
    /// <div data-ref="foo"></div>
    ///
    /// <!-- Access the element's tag name -->
    /// <span data-text="$foo.tagName"></span>
    ///
    /// <!-- Use a case modifier -->
    /// <div data-ref:my-signal__case.kebab></div>
    /// ]]>
    ///</example>
    public static Attr Ref(string signalName, CaseModifier? modifier = null)
    {
        return new Attr($"data-ref:{signalName}{modifier.ToCaseString()}");
    }

    /// <summary>
    /// Shows or hides an element based on whether an expression evaluates to true or false.
    /// For custom visibility logic, consider using data-class instead.
    /// </summary>
    /// <param name="expression">The expression controlling visibility</param>
    /// <returns>A DataStar data-show attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <div data-show="$foo"></div>
    ///
    /// <!-- Hide initially to prevent flicker -->
    /// <div data-show="$foo" style="display: none"></div>
    /// ]]>
    ///</example>
    public static Attr Show(string expression)
    {
        return new Attr("data-show", expression);
    }

    /// <summary>
    /// Patches a single signal into the existing signals.
    /// Keys are converted to camel case by default. Signals starting with an underscore are ignored by default.
    /// </summary>
    /// <param name="signalName">Signal name (dot-notation allowed)</param>
    /// <param name="expression">Value to assign to the signal</param>
    /// <param name="modifier">Optional  case modifier </param>
    /// <param name="ifMissing">Optional flag to patch only missing signals</param>
    /// <returns>A DataStar data-signals attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <div data-signals:foo="1"></div>
    /// <div data-signals:foo.bar="1"></div>
    /// <div data-signals:my-signal__case.kebab="1"
    ///      data-signals:foo__ifmissing="1"></div>
    /// ]]>
    ///</example>
    public static Attr Signals(string signalName, string expression, CaseModifier? modifier = null,
        bool ifMissing = false)
    {
        var sb = new StringBuilder($"data-signals:{signalName}");
        if (modifier != null)
            sb.Append(modifier.ToCaseString());
        if (ifMissing)
            sb.Append("__ifmissing");

        return new Attr(sb.ToString(), expression);
    }

    /// <summary>
    /// Patches multiple signals at once using key-value pairs.
    /// Keys are converted to camel case by default. Signals starting with an underscore are ignored by default.
    /// </summary>
    /// <param name="signals">Dictionary of signal names to expressions</param>
    /// <param name="modifier">Optional modifier controlling case</param>
    /// <param name="ifMissing">Optional flag to patch only missing signals</param>
    /// <returns>A DataStar data-signals attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <div data-signals="{foo: {bar: 1, baz: 2}}"></div>
    /// ]]>
    ///</example>
    public static Attr Signals(Dictionary<string, string> signals, CaseModifier? modifier = null,
        bool ifMissing = false)
    {
        var sb = new StringBuilder("data-signals");
        if (modifier != null)
            sb.Append(modifier.ToCaseString());
        if (ifMissing)
            sb.Append("__ifmissing");
        sb.Append('=')
            .Append(JsonSerializer.Serialize(signals));

        return new Attr(sb.ToString());
    }

    /// <summary>
    /// Sets a single inline style property based on an expression and keeps it in sync.
    /// Falsy values restore the original inline style or remove the property.
    /// </summary>
    /// <param name="property">CSS property name</param>
    /// <param name="expression">Expression for the value</param>
    /// <returns>A DataStar data-style attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <div data-style:display="$hiding && 'none'"></div>
    /// <div data-style:background-color="$red ? 'red' : 'blue'"></div>
    /// ]]>
    /// </example>
    public static Attr Style(string property, string expression)
    {
        return new Attr($"data-style:{property}", expression);
    }
    /// <summary>
    /// Sets multiple inline style properties at once.
    /// Falsy values restore the original inline style or remove the property.
    /// </summary>
    /// <param name="styles">Dictionary of CSS property names to expressions</param>
    /// <returns>A DataStar data-style attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <div data-style="{
    ///     display: $hiding ? 'none' : 'flex',
    ///     'background-color': $red ? 'red' : 'green'
    /// }"></div>
    /// ]]>
    /// </example>
    public static Attr Style(Dictionary<string, string> styles)
    {
        return new Attr("data-style=", JsonSerializer.Serialize(styles));
    }
    /// <summary>
    /// Binds the text content of an element to an expression.
    /// </summary>
    /// <param name="expression">Expression to bind as text content</param>
    /// <returns>A DataStar data-text attribute</returns>
    /// <example>
    /// <![CDATA[
    /// <div data-text="$foo"></div>
    /// ]]>
    //</example>
    public static Attr Text(string expression)
    {
        return new Attr("data-text", expression);
    }

}