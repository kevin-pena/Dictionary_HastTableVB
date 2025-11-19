Imports System
Imports Dictionary_HashTable
Imports Dictionary_HastTableVB.Dictionary_HashTable

Module Program

    Sub Main()
        Dim tabla As New TablaHash(Of String, String)()
        Dim diccionario As New Diccionario(Of String, String)()

        While True
            Console.Clear()
            Console.WriteLine("MENÚ PRINCIPAL")
            Console.WriteLine("1. Usar Tabla Hash")
            Console.WriteLine("2. Usar Diccionario")
            Console.WriteLine("0. Salir")
            Console.Write(vbLf & "Selecciona una opción: ")

            Dim opcion As String = Console.ReadLine()

            Select Case opcion
                Case "1"
                    MenuTablaHash(tabla)
                Case "2"
                    MenuDiccionario(diccionario)
                Case "0"
                    Console.WriteLine("Saliendo del programa...")
                    Return
                Case Else
                    Console.WriteLine("Opción no válida. Intenta nuevamente.")
                    Console.ReadKey()
            End Select
        End While
    End Sub


    '  SUBMENÚ TABLA HASH

    Sub MenuTablaHash(tabla As TablaHash(Of String, String))
        While True
            Console.Clear()
            Console.WriteLine("MENÚ TABLA HASH")
            Console.WriteLine("1. Insertar")
            Console.WriteLine("2. Buscar")
            Console.WriteLine("3. Eliminar")
            Console.WriteLine("4. Mostrar tabla completa")
            Console.WriteLine("5. Limpiar tabla")
            Console.WriteLine("6. Contar elementos")
            Console.WriteLine("7. Mostrar todas las claves")
            Console.WriteLine("8. Mostrar todos los valores")
            Console.WriteLine("9. Verificar clave")
            Console.WriteLine("0. Volver al menú principal")
            Console.Write(vbLf & "Selecciona una opción: ")

            Dim opcion As String = Console.ReadLine()

            Select Case opcion
                Case "1"
                    Console.Clear()
                    Console.Write("Clave: ")
                    Dim clave = Console.ReadLine()
                    Console.Write("Valor: ")
                    Dim valor = Console.ReadLine()
                    tabla.Insertar(clave, valor)
                    Console.ReadKey()

                Case "2"
                    Console.Clear()
                    Console.Write("Clave a buscar: ")
                    Dim claveBuscar = Console.ReadLine()
                    Dim valorEncontrado = tabla.Buscar(claveBuscar)

                    If valorEncontrado IsNot Nothing Then
                        Console.WriteLine($"Valor encontrado: {valorEncontrado}")
                    Else
                        Console.WriteLine("Clave no encontrada.")
                    End If

                    Console.ReadKey()

                Case "3"
                    Console.Clear()
                    Console.Write("Clave a eliminar: ")
                    tabla.Eliminar(Console.ReadLine())
                    Console.ReadKey()

                Case "4"
                    Console.Clear()
                    tabla.Mostrar()
                    Console.ReadKey()

                Case "5"
                    tabla.Clear()
                    Console.ReadKey()

                Case "6"
                    Console.Clear()
                    Console.WriteLine($"Cantidad de elementos: {tabla.Count()}")
                    Console.ReadKey()

                Case "7"
                    Console.Clear()
                    Dim claves = tabla.GetKeys()
                    Console.WriteLine("Claves almacenadas:")
                    If claves.Count = 0 Then
                        Console.WriteLine("(Sin elementos)")
                    Else
                        For Each c In claves
                            Console.WriteLine($"- {c}")
                        Next
                    End If
                    Console.ReadKey()

                Case "8"
                    Console.Clear()
                    Dim valores = tabla.GetValues()
                    Console.WriteLine("Valores almacenados:")
                    If valores.Count = 0 Then
                        Console.WriteLine("(Sin elementos)")
                    Else
                        For Each v In valores
                            Console.WriteLine($"- {v}")
                        Next
                    End If
                    Console.ReadKey()

                Case "9"
                    Console.Clear()
                    Console.Write("Clave a verificar: ")
                    Dim claveVerificar = Console.ReadLine()
                    Dim existe = tabla.ContainsKey(claveVerificar)

                    If existe Then
                        Console.WriteLine($"La clave '{claveVerificar}' existe en la tabla.")
                    Else
                        Console.WriteLine($"La clave '{claveVerificar}' no existe en la tabla.")
                    End If
                    Console.ReadKey()

                Case "0"
                    Exit Sub

                Case Else
                    Console.WriteLine("Opción no válida.")
                    Console.ReadKey()
            End Select
        End While
    End Sub

    ' 🟩 SUBMENÚ DICCIONARIO

    Sub MenuDiccionario(diccionario As Diccionario(Of String, String))
        While True
            Console.Clear()
            Console.WriteLine("MENÚ DICCIONARIO")
            Console.WriteLine("1. Insertar")
            Console.WriteLine("2. Buscar")
            Console.WriteLine("3. Eliminar")
            Console.WriteLine("4. Mostrar diccionario completo")
            Console.WriteLine("5. Limpiar diccionario")
            Console.WriteLine("6. Contar elementos")
            Console.WriteLine("7. Mostrar todas las claves")
            Console.WriteLine("8. Mostrar todos los valores")
            Console.WriteLine("9. Verificar clave")
            Console.WriteLine("0. Volver al menú principal")
            Console.Write(vbLf & "Selecciona una opción: ")

            Dim opcion As String = Console.ReadLine()

            Select Case opcion
                Case "1"
                    Console.Clear()
                    Console.Write("Clave: ")
                    Dim clave = Console.ReadLine()
                    Console.Write("Valor: ")
                    Dim valor = Console.ReadLine()
                    diccionario.Insertar(clave, valor)
                    Console.ReadKey()

                Case "2"
                    Console.Clear()
                    Console.Write("Clave a buscar: ")
                    Dim claveBuscar = Console.ReadLine()
                    Dim valorEncontrado = diccionario.Buscar(claveBuscar)

                    If valorEncontrado IsNot Nothing Then
                        Console.WriteLine($"Valor encontrado: {valorEncontrado}")
                    Else
                        Console.WriteLine("Clave no encontrada.")
                    End If

                    Console.ReadKey()

                Case "3"
                    Console.Clear()
                    Console.Write("Clave a eliminar: ")
                    diccionario.Eliminar(Console.ReadLine())
                    Console.ReadKey()

                Case "4"
                    Console.Clear()
                    diccionario.Mostrar()
                    Console.ReadKey()

                Case "5"
                    diccionario.Clear()
                    Console.ReadKey()

                Case "6"
                    Console.Clear()
                    Console.WriteLine($"Cantidad de elementos: {diccionario.Count()}")
                    Console.ReadKey()

                Case "7"
                    Console.Clear()
                    Dim claves = diccionario.GetKeys()
                    Console.WriteLine("Claves almacenadas:")
                    If claves.Count = 0 Then
                        Console.WriteLine("(Sin elementos)")
                    Else
                        For Each c In claves
                            Console.WriteLine($"- {c}")
                        Next
                    End If
                    Console.ReadKey()

                Case "8"
                    Console.Clear()
                    Dim valores = diccionario.GetValues()
                    Console.WriteLine("Valores almacenados:")
                    If valores.Count = 0 Then
                        Console.WriteLine("(Sin elementos)")
                    Else
                        For Each v In valores
                            Console.WriteLine($"- {v}")
                        Next
                    End If
                    Console.ReadKey()

                Case "9"
                    Console.Clear()
                    Console.Write("Clave a verificar: ")
                    Dim claveVerificar = Console.ReadLine()
                    Dim existe = diccionario.ContainsKey(claveVerificar)

                    If existe Then
                        Console.WriteLine($"La clave '{claveVerificar}' existe en el diccionario.")
                    Else
                        Console.WriteLine($"La clave '{claveVerificar}' no existe en el diccionario.")
                    End If
                    Console.ReadKey()

                Case "0"
                    Exit Sub

                Case Else
                    Console.WriteLine("Opción no válida.")
                    Console.ReadKey()
            End Select
        End While
    End Sub

End Module

