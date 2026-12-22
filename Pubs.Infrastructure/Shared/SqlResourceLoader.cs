using System.Reflection;

namespace Pubs.Infrastructure.Shared
{
    public static class SqlResourceLoader
    {
        public static string LoadSql(string resourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            using Stream? stream = assembly.GetManifestResourceStream(resourceName);

            if (stream == null)
            {
                throw new FileNotFoundException("Fichier SQL introuvable : " + resourceName);
            }

            using StreamReader reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
