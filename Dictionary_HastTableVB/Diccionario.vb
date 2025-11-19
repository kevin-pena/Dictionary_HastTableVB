Imports System
Imports System.Collections.Generic

Namespace Dictionary_HashTable

    Friend Class Diccionario(Of TKey, TValue)

        Private datos As Dictionary(Of TKey, TValue)

        Public Sub New()
            datos = New Dictionary(Of TKey, TValue)()
        End Sub

        Public Sub Insertar(clave As TKey, valor As TValue)
            If datos.ContainsKey(clave) Then
                Console.WriteLine($"La clave '{clave}' ya existe. El valor será reemplazado.")
                datos(clave) = valor
            Else
                datos.Add(clave, valor)
                Console.WriteLine($"Clave '{clave}' insertada correctamente.")
            End If
        End Sub

        Public Function Buscar(clave As TKey) As TValue
            If datos.ContainsKey(clave) Then
                Return datos(clave)
            Else
                Return Nothing
            End If
        End Function

        Public Function Eliminar(clave As TKey) As Boolean
            Return datos.Remove(clave)
        End Function

        Public Sub Mostrar()
            Console.WriteLine(vbLf & "DICCIONARIO")

            If datos.Count = 0 Then
                Console.WriteLine("El diccionario está vacío.")
                Return
            End If

            For Each par In datos
                Console.WriteLine($"{par.Key} -> {par.Value}")
            Next
        End Sub

        Public Sub Clear()
            datos.Clear()
            Console.WriteLine("El diccionario ha sido limpiado por completo.")
        End Sub

        Public Function Count() As Integer
            Return datos.Count
        End Function

        Public Function ContainsKey(clave As TKey) As Boolean
            Return datos.ContainsKey(clave)
        End Function

        Public Function GetKeys() As List(Of TKey)
            Return New List(Of TKey)(datos.Keys)
        End Function

        Public Function GetValues() As List(Of TValue)
            Return New List(Of TValue)(datos.Values)
        End Function

    End Class

End Namespace
