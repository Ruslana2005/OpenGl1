using System;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Graphics.OpenGL;

namespace OpenGLTriangle
{
    class Program
    {
        // ====================================================
        // ФУНКЦИЯ ДЛЯ ПРОВЕРКИ ОШИБОК КОМПИЛЯЦИИ ШЕЙДЕРОВ
        // ====================================================
        static void CheckShaderCompileErrors(int shader, string shaderType)
        {
            // Получаем статус компиляции
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);

            if (success == 0) // Если есть ошибка
            {
                // Получаем лог ошибки
                string infoLog = GL.GetShaderInfoLog(shader);
                Console.WriteLine($"ОШИБКА КОМПИЛЯЦИИ {shaderType} ШЕЙДЕРА:");
                Console.WriteLine(infoLog);
            }
            else
            {
                Console.WriteLine($"✓ {shaderType} шейдер скомпилирован успешно");
            }
        }

        // ====================================================
        // ФУНКЦИЯ ДЛЯ ПРОВЕРКИ ОШИБОК ЛИНКОВКИ ПРОГРАММЫ
        // ====================================================
        static void CheckProgramLinkErrors(int program)
        {
            // Получаем статус линковки
            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int success);

            if (success == 0) // Если есть ошибка
            {
                // Получаем лог ошибки
                string infoLog = GL.GetProgramInfoLog(program);
                Console.WriteLine($"ОШИБКА ЛИНКОВКИ ШЕЙДЕРНОЙ ПРОГРАММЫ:");
                Console.WriteLine(infoLog);
            }
            else
            {
                Console.WriteLine("✓ Шейдерная программа слинкована успешно");
            }
        }

        // ====================================================
        // ФУНКЦИЯ ДЛЯ ПРОВЕРКИ ОШИБОК OPENGL 
        // ====================================================
        static void CheckGLError(string operation)
        {

            OpenTK.Graphics.OpenGL.ErrorCode error = GL.GetError();

            if (error != OpenTK.Graphics.OpenGL.ErrorCode.NoError)
            {
                Console.WriteLine($"OpenGL ошибка при {operation}: {error}");
            }
        }

        static void Main(string[] args)
        {
            // ====================================================
            // НАСТРОЙКА ОКНА
            // ====================================================
            var gameSettings = GameWindowSettings.Default;
            var nativeSettings = NativeWindowSettings.Default;

            nativeSettings.Size = new OpenTK.Mathematics.Vector2i(800, 600);
            nativeSettings.Title = "OpenGL Triangle - Лабораторная работа";
            nativeSettings.API = ContextAPI.OpenGL;
            nativeSettings.APIVersion = new Version(3, 3);
            nativeSettings.Profile = ContextProfile.Core;

            // СОЗДАЕМ ОКНО
            using (var window = new GameWindow(gameSettings, nativeSettings))
            {
                // ====================================================
                // ПЕРЕМЕННЫЕ ДЛЯ ОБЪЕКТОВ OPENGL
                // ====================================================
                int vertexShader = 0;          // Вершинный шейдер
                int fragmentShader = 0;        // Фрагментный шейдер
                int shaderProgram = 0;         // Шейдерная программа
                int VBO = 0;                   // Vertex Buffer Object
                int VAO = 0;                   // Vertex Array Object
                int positionAttrib = -1;       // Атрибут позиции

                // ====================================================
                // ДАННЫЕ ТРЕУГОЛЬНИКА
                // ====================================================
                float[] triangleVertices = {
                    -0.5f, -0.5f, 0.0f,  // Левая нижняя вершина
                     0.5f, -0.5f, 0.0f,  // Правая нижняя вершина
                     0.0f,  0.5f, 0.0f   // Верхняя вершина
                };

                // ====================================================
                // ИСХОДНЫЙ КОД ШЕЙДЕРОВ
                // ====================================================
                string vertexShaderSource = @"
                    #version 330 core
                    layout (location = 0) in vec3 aPos;
                    
                    void main()
                    {
                        gl_Position = vec4(aPos, 1.0);
                    }
                ";

                string fragmentShaderSource = @"
                    #version 330 core
                    out vec4 FragColor;
                    
                    void main()
                    {
                        FragColor = vec4(0.0, 1.0, 0.0, 1.0); // ЗЕЛЕНЫЙ ЦВЕТ
                    }
                ";

                // ====================================================
                // СОБЫТИЕ ЗАГРУЗКИ ОКНА - ИНИЦИАЛИЗАЦИЯ
                // ====================================================
                window.Load += () =>
                {
                    Console.WriteLine("========================================");
                    Console.WriteLine("НАЧАЛО ИНИЦИАЛИЗАЦИИ OPENGL");
                    Console.WriteLine("========================================");

                    // ----------------------------------------------------
                    // ШАГ 1: ИНИЦИАЛИЗАЦИЯ ШЕЙДЕРОВ
                    // ----------------------------------------------------
                    Console.WriteLine("\n[ШАГ 1] Создание и компиляция шейдеров:");

                    // 1.1. СОЗДАНИЕ ОБЪЕКТА ВЕРШИННОГО ШЕЙДЕРА
                    Console.WriteLine("  1.1 glCreateShader - создаем вершинный шейдер");
                    vertexShader = GL.CreateShader(ShaderType.VertexShader);
                    CheckGLError("glCreateShader (вершинный)");

                    // 1.2. ИНИЦИАЛИЗАЦИЯ ИСХОДНЫМ КОДОМ
                    Console.WriteLine("  1.2 glShaderSource - загружаем исходный код");
                    GL.ShaderSource(vertexShader, vertexShaderSource);
                    CheckGLError("glShaderSource (вершинный)");

                    // 1.3. КОМПИЛЯЦИЯ ШЕЙДЕРА
                    Console.WriteLine("  1.3 glCompileShader - компилируем шейдер");
                    GL.CompileShader(vertexShader);
                    CheckGLError("glCompileShader (вершинный)");

                    // 1.4. ОБРАБОТКА ОШИБОК КОМПИЛЯЦИИ
                    Console.WriteLine("  1.4 Проверка ошибок компиляции");
                    CheckShaderCompileErrors(vertexShader, "ВЕРШИННЫЙ");

                    // ТО ЖЕ САМОЕ ДЛЯ ФРАГМЕНТНОГО ШЕЙДЕРА
                    Console.WriteLine("\n  Повторяем для фрагментного шейдера:");
                    fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
                    GL.ShaderSource(fragmentShader, fragmentShaderSource);
                    GL.CompileShader(fragmentShader);
                    CheckShaderCompileErrors(fragmentShader, "ФРАГМЕНТНЫЙ");

                    // ----------------------------------------------------
                    // ШАГ 2: ИНИЦИАЛИЗАЦИЯ ШЕЙДЕРНОЙ ПРОГРАММЫ
                    // ----------------------------------------------------
                    Console.WriteLine("\n[ШАГ 2] Создание шейдерной программы:");

                    // 2.1. СОЗДАНИЕ ШЕЙДЕРНОЙ ПРОГРАММЫ
                    Console.WriteLine("  2.1 glCreateProgram - создаем программу");
                    shaderProgram = GL.CreateProgram();
                    CheckGLError("glCreateProgram");

                    // 2.2. ПРИСОЕДИНЕНИЕ ШЕЙДЕРОВ К ПРОГРАММЕ
                    Console.WriteLine("  2.2 glAttachShader - присоединяем шейдеры");
                    GL.AttachShader(shaderProgram, vertexShader);
                    GL.AttachShader(shaderProgram, fragmentShader);
                    CheckGLError("glAttachShader");

                    // 2.3. ЛИНКОВКА ПРОГРАММЫ
                    Console.WriteLine("  2.3 glLinkProgram - линкуем программу");
                    GL.LinkProgram(shaderProgram);
                    CheckGLError("glLinkProgram");

                    // 2.4. ОБРАБОТКА ОШИБОК ЛИНКОВКИ
                    Console.WriteLine("  2.4 Проверка ошибок линковки");
                    CheckProgramLinkErrors(shaderProgram);

                    // ----------------------------------------------------
                    // ШАГ 3: ПОЛУЧЕНИЕ ID АТТРИБУТОВ
                    // ----------------------------------------------------
                    Console.WriteLine("\n[ШАГ 3] Получение location атрибутов:");

                    // 3.1. ПОЛУЧАЕМ LOCATION АТРИБУТА
                    Console.WriteLine("  3.1 glGetAttribLocation - получаем location атрибута 'aPos'");
                    positionAttrib = GL.GetAttribLocation(shaderProgram, "aPos");
                    CheckGLError("glGetAttribLocation");

                    // 3.2. ПРОВЕРКА РЕЗУЛЬТАТА
                    Console.WriteLine($"  3.2 Проверка: location = {positionAttrib}");
                    if (positionAttrib == -1)
                    {
                        Console.WriteLine("  ⚠ ВНИМАНИЕ: Атрибут 'aPos' не найден!");
                        Console.WriteLine("  Возможные причины:");
                        Console.WriteLine("  - Неправильное имя атрибута в шейдере");
                        Console.WriteLine("  - Шейдер не скомпилировался правильно");
                        Console.WriteLine("  - Атрибут не используется и оптимизирован");
                    }
                    else
                    {
                        Console.WriteLine("  ✓ Атрибут найден успешно");
                    }

                    // ----------------------------------------------------
                    // ШАГ 4: ИНИЦИАЛИЗАЦИЯ VBO
                    // ----------------------------------------------------
                    Console.WriteLine("\n[ШАГ 4] Создание и настройка VBO:");

                    // 4.1. СОЗДАНИЕ VAO (ВАЖНО ДЛЯ СОВРЕМЕННОГО OPENGL)
                    Console.WriteLine("  4.1 glGenVertexArrays - создаем VAO");
                    VAO = GL.GenVertexArray();
                    CheckGLError("glGenVertexArrays");

                    // БИНДИМ VAO (начинаем работать с ним)
                    Console.WriteLine("  4.2 glBindVertexArray - биндим VAO");
                    GL.BindVertexArray(VAO);
                    CheckGLError("glBindVertexArray");

                    // 4.2. СОЗДАНИЕ VBO
                    Console.WriteLine("  4.3 glGenBuffers - создаем VBO");
                    VBO = GL.GenBuffer();
                    CheckGLError("glGenBuffers");

                    // 4.3. БИНДИНГ VBO
                    Console.WriteLine("  4.4 glBindBuffer - биндим VBO (указываем тип GL_ARRAY_BUFFER)");
                    GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
                    CheckGLError("glBindBuffer");

                    // 4.4. ЗАПОЛНЕНИЕ VBO ДАННЫМИ
                    Console.WriteLine("  4.5 glBufferData - загружаем данные вершин в буфер");
                    GL.BufferData(BufferTarget.ArrayBuffer,
                        triangleVertices.Length * sizeof(float),  // Размер в байтах
                        triangleVertices,                         // Данные
                        BufferUsageHint.StaticDraw);              // Способ использования
                    CheckGLError("glBufferData");

                    // НАСТРОЙКА УКАЗАТЕЛЯ НА АТТРИБУТ
                    Console.WriteLine("  4.6 glVertexAttribPointer - настраиваем указатель атрибута");
                    GL.VertexAttribPointer(positionAttrib,  // location атрибута
                        3,                                   // Количество компонентов (x, y, z)
                        VertexAttribPointerType.Float,      // Тип данных
                        false,                               // Нормализация
                        0,                                   // Шаг между вершинами
                        0);                                  // Смещение в буфере
                    CheckGLError("glVertexAttribPointer");

                    // ВКЛЮЧАЕМ АТТРИБУТ
                    Console.WriteLine("  4.7 glEnableVertexAttribArray - включаем атрибут");
                    GL.EnableVertexAttribArray(positionAttrib);
                    CheckGLError("glEnableVertexAttribArray");

                    // ----------------------------------------------------
                    // РАЗБИНДИНГ (ХОРОШИЙ ТОН)
                    // ----------------------------------------------------
                    Console.WriteLine("\n[Разбиндинг] Отвязываем буферы:");

                    // 4.5. РАЗБИНДИНГ VBO
                    Console.WriteLine("  glBindBuffer(GL_ARRAY_BUFFER, 0) - отвязываем VBO");
                    GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
                    CheckGLError("glBindBuffer (разбиндинг VBO)");

                    // РАЗБИНДИНГ VAO
                    Console.WriteLine("  glBindVertexArray(0) - отвязываем VAO");
                    GL.BindVertexArray(0);
                    CheckGLError("glBindVertexArray (разбиндинг VAO)");

                    Console.WriteLine("\n========================================");
                    Console.WriteLine("ИНИЦИАЛИЗАЦИЯ ЗАВЕРШЕНА УСПЕШНО!");
                    Console.WriteLine("========================================");
                    Console.WriteLine("\nОжидаемый результат:");
                    Console.WriteLine("- Черное окно 800x600");
                    Console.WriteLine("- Зеленый треугольник в центре");
                    Console.WriteLine("- Нажмите ESC для выхода");
                    Console.WriteLine("========================================\n");
                };

                // ====================================================
                // СОБЫТИЕ ОТРИСОВКИ КАДРА
                // ====================================================
                window.RenderFrame += (args) =>
                {
                    // ----------------------------------------------------
                    // ШАГ 5: ОТРИСОВКА СЦЕНЫ
                    // ----------------------------------------------------

                    // ОЧИСТКА ЭКРАНА (черный фон)
                    GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);  // RGBA: черный цвет
                    GL.Clear(ClearBufferMask.ColorBufferBit); // Очищаем буфер цвета

                    // 5.1. УСТАНОВКА ТЕКУЩЕЙ ШЕЙДЕРНОЙ ПРОГРАММЫ
                    GL.UseProgram(shaderProgram);
                    CheckGLError("glUseProgram");

                    // 5.2. ПРИВЯЗКА VAO
                    GL.BindVertexArray(VAO);
                    CheckGLError("glBindVertexArray (перед рисованием)");

                    // 5.3. ВКЛЮЧЕНИЕ АТТРИБУТА
                    GL.EnableVertexAttribArray(positionAttrib);

                    // 5.4. БИНДИНГ VBO
                    GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);

                    // 5.6. ОТРИСОВКА ТРЕУГОЛЬНИКА
                    GL.DrawArrays(PrimitiveType.Triangles,  // Тип примитива
                        0,                                   // Начальный индекс
                        3);                                  // Количество вершин
                    CheckGLError("glDrawArrays");

                    // ОТКЛЮЧЕНИЕ И ОТВЯЗЫВАНИЕ (хороший тон)
                    GL.DisableVertexAttribArray(positionAttrib);
                    GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
                    GL.BindVertexArray(0);
                    GL.UseProgram(0);

                    // ОТОБРАЖЕНИЕ КАДРА
                    window.SwapBuffers();
                };

                // ====================================================
                // ОБРАБОТКА ВВОДА (БЕЗ ИМПОРТА GraphicsLibraryFramework)
                // ====================================================
                window.UpdateFrame += (args) =>
                {
                    // ВЫХОД ПО НАЖАТИЮ ESC
                    if (window.KeyboardState.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Escape))
                    {
                        Console.WriteLine("\nНажата клавиша ESC - выход...");
                        window.Close();
                    }
                };

                // ====================================================
                // ОБРАБОТКА ИЗМЕНЕНИЯ РАЗМЕРА ОКНА
                // ====================================================
                window.Resize += (args) =>
                {
                    // УСТАНОВКА VIEWPORT ПРИ ИЗМЕНЕНИИ РАЗМЕРА ОКНА
                    GL.Viewport(0, 0, window.Size.X, window.Size.Y);
                    Console.WriteLine($"Размер окна изменен: {window.Size.X}x{window.Size.Y}");
                };

                // ====================================================
                // ЗАКРЫТИЕ ОКНА - ОЧИСТКА РЕСУРСОВ
                // ====================================================
                window.Closing += (args) =>
                {
                    Console.WriteLine("\n========================================");
                    Console.WriteLine("ОЧИСТКА РЕСУРСОВ");
                    Console.WriteLine("========================================");

                    // ----------------------------------------------------
                    // ШАГ 6: ОЧИСТКА РЕСУРСОВ
                    // ----------------------------------------------------

                    // 6.1. УДАЛЕНИЕ ШЕЙДЕРНОЙ ПРОГРАММЫ
                    if (shaderProgram != 0)
                    {
                        Console.WriteLine("  glDeleteProgram - удаляем шейдерную программу");
                        GL.DeleteProgram(shaderProgram);
                        CheckGLError("glDeleteProgram");
                    }

                    // УДАЛЕНИЕ ШЕЙДЕРОВ
                    if (vertexShader != 0)
                    {
                        GL.DeleteShader(vertexShader);
                        Console.WriteLine("  glDeleteShader - удаляем вершинный шейдер");
                    }

                    if (fragmentShader != 0)
                    {
                        GL.DeleteShader(fragmentShader);
                        Console.WriteLine("  glDeleteShader - удаляем фрагментный шейдер");
                    }

                    // 6.2. УДАЛЕНИЕ VBO
                    if (VBO != 0)
                    {
                        Console.WriteLine("  glDeleteBuffers - удаляем VBO");
                        GL.DeleteBuffer(VBO);
                        CheckGLError("glDeleteBuffer");
                    }

                    // УДАЛЕНИЕ VAO
                    if (VAO != 0)
                    {
                        Console.WriteLine("  glDeleteVertexArrays - удаляем VAO");
                        GL.DeleteVertexArray(VAO);
                        CheckGLError("glDeleteVertexArray");
                    }

                    Console.WriteLine("========================================");
                    Console.WriteLine("РЕСУРСЫ ОЧИЩЕНЫ. ПРОГРАММА ЗАВЕРШЕНА.");
                    Console.WriteLine("========================================");
                };

                // ====================================================
                // ЗАПУСК ГЛАВНОГО ЦИКЛА
                // ====================================================
                Console.WriteLine("\nЗапуск главного цикла OpenGL...");
                window.Run();
            }
        }
    }
}