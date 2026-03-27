Public Class Form1
    Dim cronomilisegundos As Integer = 0
    Dim cronosegundos As Integer = 0
    Dim cronominutos As Integer = 0
    Dim botoniniciarcrono As Boolean = False
    Dim tempsegundos As Integer
    Dim tempminutos As Integer
    Dim botoniniciartemp As Boolean = False

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles startcrono.Click
        If botoniniciarcrono = False Then
            Timer1.Enabled = True
            botoniniciarcrono = True
            startcrono.Text = "Stop"
        ElseIf botoniniciarcrono = True Then
            Timer1.Enabled = False
            botoniniciarcrono = False
            startcrono.Text = "Start"
        End If
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles resetcrono.Click
        cronomilisegundos = 0
        cronosegundos = 0
        cronominutos = 0
        Timer1.Enabled = False
        mil.Text = "00"
        seg.Text = "00"
        min.Text = "00"
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        cronomilisegundos = cronomilisegundos + 1

        If cronomilisegundos = 100 Then
            cronomilisegundos = 0
            cronosegundos = cronosegundos + 1
        ElseIf cronosegundos = 60 Then
            cronosegundos = 0
            cronominutos = cronominutos + 1
        End If

        min.Text = cronominutos.ToString("00")
        seg.Text = cronosegundos.ToString("00")
        mil.Text = cronomilisegundos.ToString()
    End Sub

    Private Sub starttemp_Click(sender As Object, e As EventArgs) Handles starttemp.Click
        If botoniniciartemp = False Then
            Timer2.Enabled = True
            botoniniciartemp = True
            starttemp.Text = "Stop"
        ElseIf botoniniciartemp = True Then
            Timer2.Enabled = False
            botoniniciartemp = False
            starttemp.Text = "Start"
        End If
    End Sub
End Class
