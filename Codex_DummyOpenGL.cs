// Codex.cs 
namespace Codex;
using System.Runtime.InteropServices;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Reflection;
using MethodInvoker = System.Windows.Forms.MethodInvoker;
using Microsoft.VisualBasic.FileIO;
using static Codex.Transmutation;

// ===================================== transmutation 
// ... data manipulation 
public static class Transmutation {
	// Standart input and output 
	public static void print(string text) {
		Console.WriteLine(text);
	}
	public static string input(string display) {
		Console.Write(display);
        return Console.ReadLine();
	} 
	
	// Conversion methods 
	public static float to_float(object obj)	{
		return Convert.ToSingle(obj);
	}
	public static int to_int(object obj)	{
		return Convert.ToInt32(obj);
	}
	public static double to_double(object obj) {
		return Convert.ToDouble(obj);
	}
	public static string to_string(object obj) {
		return obj?.ToString() ?? string.Empty;
	}

	// Save and Load
	public static void save(string filename, string content) {
        try
        {
            string tempPath = filename + ".tmp";
            File.WriteAllText(tempPath, content);       // Write to temp
            File.Copy(tempPath, filename, overwrite: true); // Atomic replacement
            File.Delete(tempPath);                      // Clean temp
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error saving file: " + ex.Message);
        }
    }
	public static string? load(string filename) {
        try
        {
            if (!File.Exists(filename))
                return null;

            return File.ReadAllText(filename);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error loading file: " + ex.Message);
            return null;
        }
    }
	public static T new_object_from_json<T>(string filename) where T : class, new() {
		try {
			string? data_json = load(filename);
			if (string.IsNullOrWhiteSpace(data_json)) return new T();
			T? obj = JsonSerializer.Deserialize<T>(data_json);
			return obj ?? new T();
		} catch {
			// Logar o erro pode ser útil aqui também
			return new T();
		}
	}
	
	// Filesystem 
	public static string get_exec_dir() {
        return AppContext.BaseDirectory;
    }
	public static string join(string dir, string filename) {
        return Path.Combine(dir, filename);
    }
	public static string get_dir(string fullfilename) {
        if (string.IsNullOrEmpty(fullfilename)) return null;
        return Path.GetDirectoryName(fullfilename);
    }
    public static string get_filename(string fullfilename) {
        if (string.IsNullOrEmpty(fullfilename)) return null;
        return Path.GetFileName(fullfilename);
    }
    public static string get_parent_dir(string fullpath) {
        if (string.IsNullOrEmpty(fullpath)) return null;
        var dir = Path.GetDirectoryName(fullpath);
        if (string.IsNullOrEmpty(dir)) return null;
        return Directory.GetParent(dir)?.FullName;
    }
    public static bool file_exists(string fullpath) {
        if (string.IsNullOrEmpty(fullpath)) return false;
        return File.Exists(fullpath);
    }
    public static bool is_dir(string path) {
        if (string.IsNullOrEmpty(path)) return false;
        if (!Directory.Exists(path)) return false;
        var attr = File.GetAttributes(path);
        return attr.HasFlag(FileAttributes.Directory);
    }
    public static bool is_file(string path) {
        if (string.IsNullOrEmpty(path)) return false;
        if (!File.Exists(path)) return false;
        var attr = File.GetAttributes(path);
        return !attr.HasFlag(FileAttributes.Directory);
    }
	public static List<string> get_drives() {
		return DriveInfo.GetDrives()
			.Where(d => d.IsReady)
			.Select(d => d.RootDirectory.FullName.TrimEnd('\\'))
			.ToList();
	}
	public static bool? is_file_size_at_least(string fullpath, int kilobytes) {
		try {
			var fileInfo = new FileInfo(fullpath);
			if (!fileInfo.Exists)
				return null;

			long sizeInBytes = fileInfo.Length;
			long thresholdInBytes = kilobytes * 1024L;

			return sizeInBytes >= thresholdInBytes;
		} catch {
			return null;
		}
	}
	public static string get_extension(string fullpath) {
		if (string.IsNullOrWhiteSpace(fullpath))
			return "";

		try {
			return Path.GetExtension(fullpath);
		} catch {
			return "";
		}
	}
	public static bool has_extension(List<string> paths, string ext) {
		if ( paths.Count == 0 ) return false; 
		foreach( var path in paths){
			if (get_extension(path) == ext) return true;
		}
		return false;
	}

	// List 
	public static T? Get<T>(this List<T> list, int index) {
		return (index >= 0 && index < list.Count) ? list[index] : default;
	}
	
}

// ===================================== incantation 
// ... graphical user interface and user interaction 
/* incantation 
1. new_ ; constructors 
2. add_ ; add child component 
3. on_ ; event listener setup 
*/

public static class Incantation {}

// ===================================== conjuration 
// ... system integration  

// -- END