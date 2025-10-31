using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using log4net;
using log4net.Appender;
using log4net.Repository.Hierarchy;

namespace MFMExplore
{
	public class Logging
	{
		const string cStrStdErrMsg = "Logging-Error";
		private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
		public static void Configure(String applicationName, Boolean loggingEnabled = false, String logFolderName = null, String logFileName = null)
		{
			var logEnableStr = ConfigurationManager.AppSettings["LoggingEnabled"];

			GlobalContext.Properties["LogFolder"] = ConfigurationManager.AppSettings["LogFolder"] ?? Path.Combine(Path.GetTempPath(), string.IsNullOrEmpty(logFolderName) ? applicationName : logFolderName);

			if (!loggingEnabled && (string.IsNullOrEmpty(logEnableStr) || (logEnableStr != "true"))) return;

			if (string.IsNullOrWhiteSpace(logFileName))
				GlobalContext.Properties["LogName"] = string.Format("{0}_{1:yyyyMMdd_HHmmss}.log", applicationName, DateTime.Now);
			else
				GlobalContext.Properties["LogName"] = logFileName;
			log4net.Config.XmlConfigurator.Configure();
		}

		public static void Info(Object message)
		{
			if (Log.IsInfoEnabled)
				Log.Info(message);
		}

		public static void Error(Object message)
		{
			if (Log.IsErrorEnabled)
				Log.Error(message);
		}

		public static void Warn(Object message)
		{
			if (Log.IsWarnEnabled)
				Log.Warn(message);
		}

		public static string DebugRet(Object message)
		{
			Debug(message);
			return string.Empty;
		}
		public static void Debug(Object message)
		{
			if (Log.IsDebugEnabled)
				Log.Debug(message);
		}

		private static string FormatFmtArgs(string format, object[] args, Action<object> logFct)
		{
			string result = format ?? "??null??";
			if (args.Length > 0)
			{
				try
				{
					result = String.Format(format, args);
				}
				catch (Exception ex)
				{
					try
					{
						logFct($"{cStrStdErrMsg}: {ex.GetType().ToString()}");
						logFct($"  Format: \"{format}\"");
						int i = 0;
						for (; i < args.Length - 1; i++)
						{
							logFct($"  Arg[{i}]: \"{args[i]}\"");
						}
						result = $"  Arg[{i}]: \"{args[i]}\"";
					}
					catch (Exception ex2)
					{
						result = $"{cStrStdErrMsg} at FormatFmtArgs";
						if (ex2 != null && ex2.Message != null)
							result += $": {ex2.Message}";
					}
				}
			}
			return result;
		}

		private static void LogFormatFmtArgs(string format, object[] args, Action<object> logFct)
		{
			try
			{
				logFct(FormatFmtArgs(format, args, logFct));
			}
			catch (Exception ex2)
			{
				try
				{
					string result = cStrStdErrMsg;
					if (ex2 != null && ex2.Message != null)
						result += $": {ex2.Message}";
					logFct(result);
				}
				catch (Exception)
				{ }
			}
		}

		public static string InfoRet(string format, params object[] args)
		{
			Info(format, args);
			return string.Empty;
		}
		public static void Info(string format, params object[] args)
		{
			if (Log.IsInfoEnabled)
			{
				LogFormatFmtArgs(format, args, Log.Info);
			}
		}
		public static void Info(string msg)
		{
			if (Log.IsInfoEnabled)
			{
				Log.Info(msg);
			}
		}
		public static void Error(string format, params object[] args)
		{
			if (Log.IsErrorEnabled)
			{
				LogFormatFmtArgs(format, args, Log.Error);
			}
		}
		public static void Error(string msg)
		{
			if (Log.IsErrorEnabled)
			{
				Log.Error(msg);
			}
		}
		public static void ErrorSimple(string msg, Exception ex)
		{
			Log.Error(msg + "\n" + GetMessage(ex));
		}
		public static void ErrorEx(string msg, Exception ex)
		{
			// https://logging.apache.org/log4net/release/sdk/html/M_log4net_ILog_Error.htm      ILog.Error Method (Object)
			// WARNING Note that passing an Exception to this method will print the name of the Exception but no stack trace. To print a stack trace use the [M:Error(object,Exception)] form instead.
			// https://logging.apache.org/log4net/release/sdk/html/M_log4net_ILog_Error_1.htm    ILog.Error Method (Object, Exception)
			// Log a message object with the Error level including the stack trace of the Exception passed as a parameter.
			Log.Error(msg, ex);
		}
		public static void Warn(string format, params object[] args)
		{
			if (Log.IsWarnEnabled)
			{
				//Log.WarnFormat(format, args);
				LogFormatFmtArgs(format, args, Log.Warn);
			}
		}
		public static void Warn(string msg)
		{
			if (Log.IsWarnEnabled)
			{
				Log.Warn(msg);
			}
		}
		public static string DebugRet(string format, params object[] args)
		{
			Debug(format, args);
			return string.Empty;
		}
		public static void Debug(string format, params object[] args)
		{
			if (Log.IsDebugEnabled)
			{
				LogFormatFmtArgs(format, args, Log.Debug);
			}
		}
		public static void Debug(string msg)
		{
			if (Log.IsDebugEnabled)
			{
				Log.Debug(msg);
			}
		}

		private static string GetMessage(Exception exception, int i = 1)
		{
			if (exception == null)
				return string.Empty;

			var s = exception.Message;
			if (exception.InnerException != null)
				return s += "\n" + new string(' ', i) + GetMessage(exception.InnerException, ++i);
			return s;
		}
	}
}
