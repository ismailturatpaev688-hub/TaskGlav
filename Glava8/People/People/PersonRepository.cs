using SQLite;
using People.Models;

namespace People;

public class PersonRepository
{
    string _dbPath;
    private SQLiteAsyncConnection conn;

    public string StatusMessage { get; set; }

    private async Task Init()
    {
        if (conn != null)
            return;

        conn = new SQLiteAsyncConnection(_dbPath);

        await conn.CreateTableAsync<Person>();
    }

    public PersonRepository(string dbPath)
    {
        _dbPath = dbPath;                        
    }

    public async Task AddNewPerson(string name)
    {            
        int result = 0;
        try
        {
            await Init();

            if (string.IsNullOrEmpty(name))
                throw new Exception("Требуется действительное имя");

            result = await conn.InsertAsync(new Person { Name = name });

            StatusMessage = string.Format("{0} добавлены записи (Имя: {1})", result, name);
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format("Не удалось добавить {0}. Error: {1}", name, ex.Message);
        }

    }

    public async Task<List<Person>> GetAllPeople()
    {
        try
        {
            await Init();
            return await conn.Table<Person>().ToListAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format("Не удалось получить данные. {0}", ex.Message);
        }

        return new List<Person>();
    }
}
