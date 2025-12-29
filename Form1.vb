Imports System.Net.NetworkInformation

Public Class Form1
    Private pingSender As New Ping()
    Private pingOptions As New PingOptions()
    Private isPinging As Boolean = False
    Private timeOutCounter As Integer = 0
    Private pingCounter As Integer = 0
    Private pingTimer As System.Timers.Timer
    Private lockObject As New Object()
    Private sentPackets As Integer = 0
    Private minRoundtripTime As Long = Long.MaxValue
    Private maxRoundtripTime As Long = Long.MinValue
    Private totalRoundtripTime As Long = 0
    Private minBytes As Long = Long.MaxValue
    Private maxBytes As Long = Long.MinValue
    Private minTTL As Integer = Integer.MaxValue
    Private maxTTL As Integer = Integer.MinValue
    Private totalTTL As Integer = 0
    Dim replyBytes As Long
    Dim replyTTL As Integer
    Private Sub btnStartStop_Click(sender As Object, e As EventArgs) Handles btnStartStop.Click
        If Not isPinging Then
            timeOutCounter = 0
            pingCounter = 0
            msj.Text = ""
            lblResult.Text = "Recuento de caídas: 0"
            lblResultpass.Text = "Ping Exitosos: 0"
            btnStartStop.Text = "Detener"
            pingOptions = New PingOptions(64, True)
            isPinging = True
            sentPackets = 0
            minRoundtripTime = Long.MaxValue
            maxRoundtripTime = Long.MinValue
            totalRoundtripTime = 0
            minBytes = Long.MaxValue
            maxBytes = Long.MinValue
            minTTL = Integer.MaxValue
            maxTTL = Integer.MinValue
            totalTTL = 0

            txtStatistics.Text = ""
            txtTimes.Text = ""

            pingTimer = New System.Timers.Timer()
            AddHandler pingTimer.Elapsed, AddressOf OnPingTimerElapsed
            pingTimer.Interval = 1000 ' Realizar ping cada segundo
            pingTimer.Start()
        Else
            btnStartStop.Text = "Iniciar Ping"
            isPinging = False
            pingTimer.Stop()
        End If
    End Sub

    Private Sub OnPingTimerElapsed(sender As Object, e As System.Timers.ElapsedEventArgs)
        If isPinging Then
            Try
                SyncLock lockObject ' Bloquear para asegurarse de que solo haya una operación de ping a la vez
                    Dim pingReply As PingReply = pingSender.Send(txtIP.Text, 1000, New Byte(31) {}, pingOptions)
                    sentPackets += 1

                    If pingReply.Status = IPStatus.TimedOut Then
                        timeOutCounter += 1
                        Me.Invoke(Sub() lblResult.Text = "Recuento de caídas: " & timeOutCounter.ToString())
                    ElseIf pingReply.Status = IPStatus.Success Then
                        pingCounter += 1
                        Me.Invoke(Sub() lblResultpass.Text = "Ping Exitosos: " & pingCounter.ToString())

                        Dim roundtripTime As Long = pingReply.RoundtripTime
                        minRoundtripTime = Math.Min(minRoundtripTime, roundtripTime)
                        maxRoundtripTime = Math.Max(maxRoundtripTime, roundtripTime)
                        totalRoundtripTime += roundtripTime

                        replyBytes = pingReply.Buffer.Length
                        minBytes = Math.Min(minBytes, replyBytes)
                        maxBytes = Math.Max(maxBytes, replyBytes)

                        replyTTL = pingReply.Options.Ttl
                        minTTL = Math.Min(minTTL, replyTTL)
                        maxTTL = Math.Max(maxTTL, replyTTL)
                        totalTTL += replyTTL
                    End If




                    Dim lossPercentage As Double = If(pingCounter > 0, (timeOutCounter * 100.0) / pingCounter, 100.0)



                    Dim statisticsText As String = $"Haciendo ping a {txtIP.Text} con {replyBytes} bytes de datos y un TTL (Tiempo de Vida) de {replyTTL}:" & vbCrLf &
                        $"Paquetes: enviados = {sentPackets}, recibidos = {pingCounter}, perdidos = {timeOutCounter}" & vbCrLf & $"({lossPercentage.ToString("F2")}% perdidos)"



                    Dim timesText As String = $"Tiempos aproximados de ida y vuelta en milisegundos:" & vbCrLf &
                        $"Mínimo = {minRoundtripTime}ms, Máximo = {maxRoundtripTime}ms, Media = {If(pingCounter > 0, totalRoundtripTime / pingCounter, 0).ToString("0.##")}ms"



                    Dim bytesText As String = $"Bytes: Mínimo = {minBytes}, Máximo = {maxBytes}"



                    Dim ttlText As String = $"TTL: Mínimo = {minTTL}, Máximo = {maxTTL}, Promedio = {If(pingCounter > 0, totalTTL / pingCounter, 0)}"


                    Me.Invoke(Sub()
                                  txtStatistics.Text = statisticsText
                                  txtTimes.Text = timesText & vbCrLf & bytesText & vbCrLf & ttlText
                              End Sub)
                End SyncLock


            Catch ex As Exception
                ' Manejar errores de ping
                Me.Invoke(Sub() msj.Text = "Error en el ping: " & ex.Message)
            End Try
        End If
    End Sub
    Private Sub txtIP_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIP.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Enter) Then
            e.Handled = True ' Evita el sonido de beep al presionar Enter
            btnStartStop_Click(sender, e)
        End If
    End Sub

End Class
