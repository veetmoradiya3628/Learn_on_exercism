static class LogLine
{
    public static string Message(string logLine)
    {
        if(logLine.Contains("INFO")) {   
                return logLine.Substring(7).Trim();
        }else if(logLine.Contains("ERROR")){
                return logLine.Substring(9).Trim();
        }else{
                return logLine.Substring(11).Trim();
        }
        return logLine;
    }

    public static string LogLevel(string logLine)
    {
        if(logLine.Contains("INFO")) {   
                return "info";
        }else if(logLine.Contains("ERROR")){
                return "error";
        }else{
                return "warning";
        }
        return logLine;
    }

    public static string Reformat(string logLine)
    {
        return Message(logLine) + " (" + LogLevel(logLine) + ")";
    }
}
