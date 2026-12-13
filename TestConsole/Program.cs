using System.Linq;

using Parser.Condition;
using Parser.Exceptions;
using Parser.Nodes;

using IBasicToken = Parser.Nodes.IToken;
using ResIPL = Specification.IPL.Properties.Resources;
using Result = (Parser.OpStatus Status, Parser.DataStore Data);
using ResWAD = Specification.WAD.Properties.Resources;
using ResZDoom = Specification.ZDoom.Properties.Resources;

namespace TestConsole;

internal static class Program
{
  #region Constants
  internal const string LaptopPath = @"C:\Users\johntay4\source\repos\Git";
  internal const string CheckPath = @"C:\Users\johntay4\Work";
  internal const string DesktopPath = @"D:\Git";
  internal const int LogLine = 10;
  internal const string This = nameof(Program);
  #endregion
  #region Fields
  internal static string? UserInput;
  #endregion
  #region Properties
  [AllowNull]
  internal static Library LibRef { get; set; }
  #endregion
  #region Basic Methods
  internal static void PressEnterToContinue ()
  {
    LogPart(MsgClass.BlueValue, "[");
    LogPart(MsgClass.Prompt, "Press enter to continue.");
    LogPart(MsgClass.BlueValue, "]");
    NewLine();
    _ = GetInput();
  }
  [MemberNotNull(nameof(UserInput))]
  internal static string GetInput () => UserInput = Console.ReadLine()?.ToUpperInvariant() ?? SE;
  internal static string FinishPath (string path) => Directory.Exists(CheckPath) ? $@"{LaptopPath}\{path}" : $@"{DesktopPath}\{path}";
  #endregion
  #region Menu Definition
  internal static Action<IList<object>> DoTest => item => _ = item[0] is string s && item[1] is Spec sp ? TestTextParser(s, sp) : throw new InvalidOperationException("Invalid data passed to TestTextParser");
  // MenuItem 2 "Quit"
  //internal static MenuItem Exit = new(2, "Quit", [new MenuQuitAction() { Key = CK.Enter }]);
  //internal static MenuItem LoadItem = new(0, "Load", []);
  //internal static MenuItem Test = new(1, "Test", [new TestAction() { Key = CK.Enter }]);
  //internal static MenuBase InitialMenu = new BasicMenu()
  //{
  //  Name = "main",
  //  Items = [Exit, Test],
  // CommonActions = { }
  // };
  #endregion

  [STAThread]
  internal static int Main (string[] args)
  {
#if DEBUG
    Verbosity = LogClass.Debug;
#else
    Verbosity = LogClass.Verbose;
#endif
    LibRef = Library.InitializeLibrary();

    if (args.Length == 0)
    {
      Log(MsgClass.Warning, "No files specified.", This);
    }
    else
    {
      ProcessArgs(args);
    }

    TestSelectionLoop();

    Log(MsgClass.Prompt, "Press enter to exit.", This);
    _ = Console.ReadLine();
    return 0;
  }
  private static string GetFile (string short_path) => File.ReadAllText(FinishPath(short_path));
  internal static void TestSelectionLoop ()
  {
    string file_xsd_specification = GetFile(Paths.xsd_specification);
    string file_xml_operation = GetFile(Paths.xml_operation);
    string file_json_launch = File.ReadAllText(FinishPath(Paths.json_launch));
    string file_xml_errors = File.ReadAllText(FinishPath(Paths.xml_errors));
    string file_ipl_label = File.ReadAllText(FinishPath(ResIPL.ipl_label));
    // TODO: Fix the ini in the wrong module.
    string file_ini_vncdefault = File.ReadAllText(FinishPath(ResIPL.ini_vncdefault));

    static void generic_spec<TTokenizer> (string file, Spec rule_spec) where TTokenizer : ITokenizer<IBasicToken>, new()
    {
      if (rule_spec.NodeRuleSet is null || rule_spec.TokenRuleSet is null)
      {
        Log(MsgClass.Error, "Invalid Spec - Cannot use for capture parser", This);
        return;
      }
      TTokenizer cTokenizer = new() { Rules = rule_spec.TokenRuleSet };
      IEnumerable<IBasicToken> cTokens = cTokenizer.Tokenize(file);
      CaptureTokenProcessor cProcessor = new(cTokens, rule_spec.NodeRuleSet);
      cProcessor.Process();
      cProcessor.Context?.Print(0);
      PressEnterToContinue();
    }

  Start:
    Console.Clear();
    Log(MsgClass.GreenInfo, $"Library contains: {LibRef.Values.Select(s => s.Name).TextJoin(", ")}", This);
    Log(MsgClass.Prompt, "Select a test. (wad/xml/mapinfo/acs/ini/json/ipl/expr)", This);
    switch (GetInput())
    {
      case "EXPR":
        Log(MsgClass.Prompt, "Enter an expression to parse", This);
        string expr = GetInput();
        ParsedExpression pexpr = new(expr);
        pexpr.GetSequence()?.Foreach(i => Log(MsgClass.BlueInfo, $"{i}", This));
        if (pexpr is null)
          Log(MsgClass.Error, "Expression parse failed.", This);
        break;
      case "XML":
        Log(MsgClass.Prompt, "Select a version. (capture/group/match/xparser)", This);
        switch (GetInput())
        {
          case "CAPTURE":
            generic_spec<CaptureTokenizer>(file_xsd_specification, LibRef["xml"]);
            generic_spec<CaptureTokenizer>(file_xml_operation, LibRef["xml"]);
            generic_spec<CaptureTokenizer>(file_xml_errors, LibRef["xml"]);
            goto Prompt;
          case "GROUP":
            generic_spec<GroupTokenizer>(file_xsd_specification, LibRef["xml"]);
            generic_spec<GroupTokenizer>(file_xml_operation, LibRef["xml"]);
            generic_spec<GroupTokenizer>(file_xml_errors, LibRef["xml"]);
            goto Prompt;
          case "XPARSER":
            InitialTest(LibRef["xml"], file_xml_operation, use_file_as_text_input: true);
            InitialTest(LibRef["xml"], file_xml_errors, use_file_as_text_input: true);
            InitialTest(LibRef["xml"], ResZDoom.xml_acs);
            goto Prompt;
          case "MATCH":
            generic_spec<MatchTokenizer>(file_xsd_specification, LibRef["xml"]);
            goto Prompt;
          default:
            Log(MsgClass.Error, "Invalid choice.", This);
            goto Prompt;
          Prompt:
            PressEnterToContinue();
            break;
        }
        break;
      case "JSON":
        Log(MsgClass.Prompt, "Select a version. (capture/xparser)", This);
        switch (GetInput())
        {
          case "CAPTURE":
            generic_spec<CaptureTokenizer>(file_json_launch, LibRef["json"]);
            break;
          case "XPARSER":
            InitialTest(LibRef["json"], Paths.json_error);
            InitialTest(LibRef["json"], Paths.json_launch);
            break;
          default:
            Log(MsgClass.Error, "Invalid choice.", This);
            break;
        }
        break;
      case "WAD":
        InitialTest("wad", ResWAD.wad_rpg03);
        InitialTest("wad", ResWAD.wad_pl2);
        InitialTest("wad", ResWAD.wad_tnt);
        break;
      case "MAPINFO":
        InitialTest(LibRef["zdoom.MapInfo"], ResZDoom.mapinfo_common);
        break;
      case "DECORATE":
        InitialTest(LibRef["zdoom.Decorate"], ResZDoom.dec_mkii);
        break;
      case "ACS":
        InitialTest(LibRef["zdoom.ACS"], ResZDoom.acs_rpglevel);
        InitialTest(LibRef["zdoom.ACS"], ResZDoom.acs_rpgmfunc);
        InitialTest(LibRef["zdoom.ACS"], ResZDoom.acs_foolib);
        InitialTest(LibRef["zdoom.ACS"], ResZDoom.acs_sample);
        break;
      case "SNDINFO":
        InitialTest(LibRef["zdoom.SndInfo"], ResZDoom.sndinfo_test);
        break;
      case "UDMF":
        InitialTest(LibRef["zdoom.UDMF"], ResZDoom.udmf_sample);
        InitialTest(LibRef["zdoom.UDMF"], ResZDoom.udmf_map00);
        break;
      case "INI":
        InitialTest(LibRef["ini"], file_ini_vncdefault, use_file_as_text_input: true);
        break;
      case "ZS" or "ZSCRIPT":
        InitialTest(LibRef["zdoom.ZScript"], ResZDoom.zs_demon);
        break;
      case "IPL":
        Log(MsgClass.Prompt, "Select a version. (capture/xparser)", This);
        switch (GetInput())
        {
          case "CAPTURE":
            generic_spec<CaptureTokenizer>(file_ipl_label, LibRef["ipl"]);
            break;
          case "XPARSER":
            InitialTest(LibRef["ipl"], ResIPL.ipl_simple);
            InitialTest(LibRef["ipl"], ResIPL.ipl_label);
            break;
          default:
            Log(MsgClass.Error, "Invalid choice.", This);
            break;
        }
        break;
      case "EXIT" or "QUIT":
        Environment.Exit(0);
        throw new QuitException();
      case "":
        Log(MsgClass.Warning, "Nothing selected, enter a test, or type exit or quit to exit the program.", This);
        break;
      default:
        Log(MsgClass.Warning, "Unknown test.", This);
        break;
    }
    Log(MsgClass.Prompt, "Press enter to return to the test selection.", This);
    _ = GetInput();
    goto Start;
  }
  internal static void ProcessArgs (string[] args)
  {
    OpStatus status;
    DataStore data;
    foreach (string path in args)
    {
      string? specName = LibRef.CheckFile(path);
      Spec? spec = LibRef.Lookup(specName);

      while (spec is null)
      {
        Log(MsgClass.Warning, $"Spec {specName} not found. Enter a valid Spec name", This);
        specName = GetInput();
        spec = LibRef.Lookup(specName);
      }

      (status, data) = XParser.ParseFile(spec, path);

      Log(MsgClass.Debug, "OpStatus is " + status, This);
      Log(MsgClass.Debug, "Result count = " + data.Count, This);
    }
  }

  internal static void InitialTest (string spec, string file)
  {
    if (!LibRef.TryLookup(spec, out Spec? lookup_spec))
    {
      Log(MsgClass.Error, $"Cannot start test of '{Path.GetFileName(file)}' with '{spec}', the spec was not found.", This);
    }
    else
    {
      InitialTest(lookup_spec, file);
    }
  }
  internal static Result StepAndOutput<T> (T data, Spec spec)
  {
    XParser parser = new(spec);
    parser.SetInput(data);
    OpStatus result = OpStatus.AtStart;
    foreach (var os in parser.StepThrough())
    {
      result = os;
      Log(MsgClass.Warning, "The operation " + parser.CurrentOp + " resulted in " + os, This);
      parser.QueryOperation();
    }
    return (result, parser.Data);
  }
  internal static void InitialTest (Spec spec, string file, bool use_file_as_text_input = false)
  {
    ClearLog();
    if (use_file_as_text_input)
      Log(MsgClass.Warning, $"Starting test, using text data with '{spec.Name}'.", This);
    else
      Log(MsgClass.Warning, $"Starting test of '{Path.GetFileName(file)}' with '{spec.Name}'.", This);
    OpStatus status = OpStatus.AtStart;

    if (spec.IsTextFile && !use_file_as_text_input)
    {
      try
      {
        string data = File.ReadAllText(FinishPath(file));
        (status, _) = StepAndOutput(data, spec);
      }
      catch (FileNotFoundException)
      {
        Log(MsgClass.Error, "The path at \"" + FinishPath(file) + "\" is not valid.", This);
      }
    }
    else if (!use_file_as_text_input)
    {
      byte[] data;
      try
      {
        data = File.ReadAllBytes(FinishPath(file));
      }
      catch (FileNotFoundException)
      {
        Log(MsgClass.Error, $"File {file} not found.", This);
        data = [];
      }

      (status, _) = StepAndOutput(data, spec);
    }
    else if (spec.IsTextFile && use_file_as_text_input)
    {
      (status, _) = StepAndOutput(file, spec);
    }
    else
    {
      Log(MsgClass.Error, "Error: The spec provided is not a text file, but text input was provided.", This);
      return;
    }
    Log(MsgClass.Warning, $"Operations have concluded with status {status}.", This);
  }

  internal static Result TestTextParser (string path, Spec spec)
  {
    DataStore data;
    OpStatus status;
    if (spec.IsTextFile)
    {
      string content = File.ReadAllText(path);
      (status, data) = StepAndOutput(content, spec);
    }
    else
    {
      Memory<byte> bytes = File.ReadAllBytes(path);
      (status, data) = StepAndOutput(bytes, spec);
    }

    Log(MsgClass.BlueInfo, $"The {spec.Name} test resulted in {status}.", This);
    return (status, data);
  }
}
