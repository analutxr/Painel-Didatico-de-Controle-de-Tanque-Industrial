/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 30/07/2026
 * Time: 08:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace PainelTanqueIndustrial
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.GroupBox grpLeituras;
		private System.Windows.Forms.TextBox txtNivel;
		private System.Windows.Forms.TextBox txtTemperatura;
		private System.Windows.Forms.TextBox txtOperador;
		private System.Windows.Forms.Label lblNivel;
		private System.Windows.Forms.Label lblTemperatura;
		private System.Windows.Forms.Label lblOperador;
		private System.Windows.Forms.GroupBox grpAcionamentos;
		private System.Windows.Forms.GroupBox grpStatus;
		private System.Windows.Forms.GroupBox grpEventos;
		private System.Windows.Forms.Button btnProcessar;
		private System.Windows.Forms.Label lblStatusValvula;
		private System.Windows.Forms.Label lblStatusVentilador;
		private System.Windows.Forms.Button btnAbrirValvula;
		private System.Windows.Forms.Label lblStatusBomba;
		private System.Windows.Forms.Button btnFecharValvula;
		private System.Windows.Forms.Button btnDesligarVentilador;
		private System.Windows.Forms.Button btnLigarVentilador;
		private System.Windows.Forms.Button btnDesligarBomba;
		private System.Windows.Forms.Button btnLigarBomba;
		private System.Windows.Forms.Label lblCondicao;
		private System.Windows.Forms.ListBox lstEventos;
		private System.Windows.Forms.Button btnEmergencia;
		private System.Windows.Forms.Button btnLimpar;
		private System.Windows.Forms.Button btnSair;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.lblTitulo = new System.Windows.Forms.Label();
			this.grpLeituras = new System.Windows.Forms.GroupBox();
			this.btnProcessar = new System.Windows.Forms.Button();
			this.txtNivel = new System.Windows.Forms.TextBox();
			this.txtTemperatura = new System.Windows.Forms.TextBox();
			this.txtOperador = new System.Windows.Forms.TextBox();
			this.lblNivel = new System.Windows.Forms.Label();
			this.lblTemperatura = new System.Windows.Forms.Label();
			this.lblOperador = new System.Windows.Forms.Label();
			this.grpAcionamentos = new System.Windows.Forms.GroupBox();
			this.lblStatusValvula = new System.Windows.Forms.Label();
			this.lblStatusVentilador = new System.Windows.Forms.Label();
			this.btnAbrirValvula = new System.Windows.Forms.Button();
			this.lblStatusBomba = new System.Windows.Forms.Label();
			this.btnFecharValvula = new System.Windows.Forms.Button();
			this.btnDesligarVentilador = new System.Windows.Forms.Button();
			this.btnLigarVentilador = new System.Windows.Forms.Button();
			this.btnDesligarBomba = new System.Windows.Forms.Button();
			this.btnLigarBomba = new System.Windows.Forms.Button();
			this.grpStatus = new System.Windows.Forms.GroupBox();
			this.lblCondicao = new System.Windows.Forms.Label();
			this.grpEventos = new System.Windows.Forms.GroupBox();
			this.lstEventos = new System.Windows.Forms.ListBox();
			this.btnEmergencia = new System.Windows.Forms.Button();
			this.btnLimpar = new System.Windows.Forms.Button();
			this.btnSair = new System.Windows.Forms.Button();
			this.grpLeituras.SuspendLayout();
			this.grpAcionamentos.SuspendLayout();
			this.grpStatus.SuspendLayout();
			this.grpEventos.SuspendLayout();
			this.SuspendLayout();
			// 
			// lblTitulo
			// 
			this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitulo.ForeColor = System.Drawing.Color.DarkSlateGray;
			this.lblTitulo.Location = new System.Drawing.Point(265, 25);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(452, 42);
			this.lblTitulo.TabIndex = 0;
			this.lblTitulo.Text = "PAINEL DIDÁTICO - TANQUE INDUSTRIAL";
			// 
			// grpLeituras
			// 
			this.grpLeituras.Controls.Add(this.btnProcessar);
			this.grpLeituras.Controls.Add(this.txtNivel);
			this.grpLeituras.Controls.Add(this.txtTemperatura);
			this.grpLeituras.Controls.Add(this.txtOperador);
			this.grpLeituras.Controls.Add(this.lblNivel);
			this.grpLeituras.Controls.Add(this.lblTemperatura);
			this.grpLeituras.Controls.Add(this.lblOperador);
			this.grpLeituras.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.grpLeituras.ForeColor = System.Drawing.Color.DarkSlateBlue;
			this.grpLeituras.Location = new System.Drawing.Point(12, 70);
			this.grpLeituras.Name = "grpLeituras";
			this.grpLeituras.Size = new System.Drawing.Size(226, 243);
			this.grpLeituras.TabIndex = 1;
			this.grpLeituras.TabStop = false;
			this.grpLeituras.Text = "Leituras";
			// 
			// btnProcessar
			// 
			this.btnProcessar.AutoSize = true;
			this.btnProcessar.BackColor = System.Drawing.Color.DodgerBlue;
			this.btnProcessar.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnProcessar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnProcessar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnProcessar.ForeColor = System.Drawing.Color.White;
			this.btnProcessar.Location = new System.Drawing.Point(82, 194);
			this.btnProcessar.Name = "btnProcessar";
			this.btnProcessar.Size = new System.Drawing.Size(78, 29);
			this.btnProcessar.TabIndex = 6;
			this.btnProcessar.Text = "Processar";
			this.btnProcessar.UseVisualStyleBackColor = false;
			this.btnProcessar.Click += new System.EventHandler(this.BtnProcessarClick);
			// 
			// txtNivel
			// 
			this.txtNivel.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.txtNivel.Location = new System.Drawing.Point(6, 157);
			this.txtNivel.Name = "txtNivel";
			this.txtNivel.Size = new System.Drawing.Size(202, 23);
			this.txtNivel.TabIndex = 5;
			// 
			// txtTemperatura
			// 
			this.txtTemperatura.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.txtTemperatura.Location = new System.Drawing.Point(6, 102);
			this.txtTemperatura.Name = "txtTemperatura";
			this.txtTemperatura.Size = new System.Drawing.Size(202, 23);
			this.txtTemperatura.TabIndex = 4;
			// 
			// txtOperador
			// 
			this.txtOperador.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.txtOperador.Location = new System.Drawing.Point(7, 50);
			this.txtOperador.Name = "txtOperador";
			this.txtOperador.Size = new System.Drawing.Size(201, 23);
			this.txtOperador.TabIndex = 3;
			// 
			// lblNivel
			// 
			this.lblNivel.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.lblNivel.ForeColor = System.Drawing.Color.Black;
			this.lblNivel.Location = new System.Drawing.Point(6, 130);
			this.lblNivel.Name = "lblNivel";
			this.lblNivel.Size = new System.Drawing.Size(100, 23);
			this.lblNivel.TabIndex = 2;
			this.lblNivel.Text = "Nível (%):";
			// 
			// lblTemperatura
			// 
			this.lblTemperatura.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.lblTemperatura.ForeColor = System.Drawing.Color.Black;
			this.lblTemperatura.Location = new System.Drawing.Point(6, 78);
			this.lblTemperatura.Name = "lblTemperatura";
			this.lblTemperatura.Size = new System.Drawing.Size(129, 21);
			this.lblTemperatura.TabIndex = 1;
			this.lblTemperatura.Text = "Temperatura (ºC):";
			// 
			// lblOperador
			// 
			this.lblOperador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblOperador.ForeColor = System.Drawing.Color.Black;
			this.lblOperador.Location = new System.Drawing.Point(6, 24);
			this.lblOperador.Name = "lblOperador";
			this.lblOperador.Size = new System.Drawing.Size(100, 23);
			this.lblOperador.TabIndex = 0;
			this.lblOperador.Text = "Operador:";
			// 
			// grpAcionamentos
			// 
			this.grpAcionamentos.Controls.Add(this.lblStatusValvula);
			this.grpAcionamentos.Controls.Add(this.lblStatusVentilador);
			this.grpAcionamentos.Controls.Add(this.btnAbrirValvula);
			this.grpAcionamentos.Controls.Add(this.lblStatusBomba);
			this.grpAcionamentos.Controls.Add(this.btnFecharValvula);
			this.grpAcionamentos.Controls.Add(this.btnDesligarVentilador);
			this.grpAcionamentos.Controls.Add(this.btnLigarVentilador);
			this.grpAcionamentos.Controls.Add(this.btnDesligarBomba);
			this.grpAcionamentos.Controls.Add(this.btnLigarBomba);
			this.grpAcionamentos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.grpAcionamentos.ForeColor = System.Drawing.Color.DarkSlateBlue;
			this.grpAcionamentos.Location = new System.Drawing.Point(265, 70);
			this.grpAcionamentos.Name = "grpAcionamentos";
			this.grpAcionamentos.Size = new System.Drawing.Size(332, 243);
			this.grpAcionamentos.TabIndex = 2;
			this.grpAcionamentos.TabStop = false;
			this.grpAcionamentos.Text = "Acionamentos";
			// 
			// lblStatusValvula
			// 
			this.lblStatusValvula.AutoSize = true;
			this.lblStatusValvula.ForeColor = System.Drawing.Color.DarkRed;
			this.lblStatusValvula.Location = new System.Drawing.Point(13, 200);
			this.lblStatusValvula.Name = "lblStatusValvula";
			this.lblStatusValvula.Size = new System.Drawing.Size(133, 17);
			this.lblStatusValvula.TabIndex = 15;
			this.lblStatusValvula.Text = "VÁLVULA: FECHADA";
			this.lblStatusValvula.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// lblStatusVentilador
			// 
			this.lblStatusVentilador.AutoSize = true;
			this.lblStatusVentilador.ForeColor = System.Drawing.Color.DarkRed;
			this.lblStatusVentilador.Location = new System.Drawing.Point(13, 127);
			this.lblStatusVentilador.Name = "lblStatusVentilador";
			this.lblStatusVentilador.Size = new System.Drawing.Size(171, 17);
			this.lblStatusVentilador.TabIndex = 12;
			this.lblStatusVentilador.Text = "VENTILADOR: DESLIGADO";
			this.lblStatusVentilador.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// btnAbrirValvula
			// 
			this.btnAbrirValvula.AutoSize = true;
			this.btnAbrirValvula.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.btnAbrirValvula.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnAbrirValvula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAbrirValvula.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAbrirValvula.ForeColor = System.Drawing.Color.Black;
			this.btnAbrirValvula.Location = new System.Drawing.Point(13, 157);
			this.btnAbrirValvula.Name = "btnAbrirValvula";
			this.btnAbrirValvula.Size = new System.Drawing.Size(131, 29);
			this.btnAbrirValvula.TabIndex = 14;
			this.btnAbrirValvula.Text = "Abrir válvula";
			this.btnAbrirValvula.UseVisualStyleBackColor = false;
			this.btnAbrirValvula.Click += new System.EventHandler(this.BtnAbrirValvulaClick);
			// 
			// lblStatusBomba
			// 
			this.lblStatusBomba.AutoSize = true;
			this.lblStatusBomba.ForeColor = System.Drawing.Color.DarkRed;
			this.lblStatusBomba.Location = new System.Drawing.Point(13, 60);
			this.lblStatusBomba.Name = "lblStatusBomba";
			this.lblStatusBomba.Size = new System.Drawing.Size(135, 17);
			this.lblStatusBomba.TabIndex = 9;
			this.lblStatusBomba.Text = "BOMBA: DESLIGADA";
			this.lblStatusBomba.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// btnFecharValvula
			// 
			this.btnFecharValvula.AutoSize = true;
			this.btnFecharValvula.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.btnFecharValvula.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnFecharValvula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnFecharValvula.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnFecharValvula.ForeColor = System.Drawing.Color.Black;
			this.btnFecharValvula.Location = new System.Drawing.Point(176, 157);
			this.btnFecharValvula.Name = "btnFecharValvula";
			this.btnFecharValvula.Size = new System.Drawing.Size(131, 29);
			this.btnFecharValvula.TabIndex = 13;
			this.btnFecharValvula.Text = "Fechar válvula";
			this.btnFecharValvula.UseVisualStyleBackColor = false;
			this.btnFecharValvula.Click += new System.EventHandler(this.BtnFecharValvulaClick);
			// 
			// btnDesligarVentilador
			// 
			this.btnDesligarVentilador.AutoSize = true;
			this.btnDesligarVentilador.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.btnDesligarVentilador.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnDesligarVentilador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDesligarVentilador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDesligarVentilador.ForeColor = System.Drawing.Color.Black;
			this.btnDesligarVentilador.Location = new System.Drawing.Point(176, 87);
			this.btnDesligarVentilador.Name = "btnDesligarVentilador";
			this.btnDesligarVentilador.Size = new System.Drawing.Size(133, 29);
			this.btnDesligarVentilador.TabIndex = 11;
			this.btnDesligarVentilador.Text = "Desligar ventilador";
			this.btnDesligarVentilador.UseVisualStyleBackColor = false;
			this.btnDesligarVentilador.Click += new System.EventHandler(this.BtnDesligarVentiladorClick);
			// 
			// btnLigarVentilador
			// 
			this.btnLigarVentilador.AutoSize = true;
			this.btnLigarVentilador.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.btnLigarVentilador.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnLigarVentilador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLigarVentilador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLigarVentilador.ForeColor = System.Drawing.Color.Black;
			this.btnLigarVentilador.Location = new System.Drawing.Point(13, 87);
			this.btnLigarVentilador.Name = "btnLigarVentilador";
			this.btnLigarVentilador.Size = new System.Drawing.Size(131, 29);
			this.btnLigarVentilador.TabIndex = 10;
			this.btnLigarVentilador.Text = "Ligar ventilador";
			this.btnLigarVentilador.UseVisualStyleBackColor = false;
			this.btnLigarVentilador.Click += new System.EventHandler(this.BtnLigarVentiladorClick);
			// 
			// btnDesligarBomba
			// 
			this.btnDesligarBomba.AutoSize = true;
			this.btnDesligarBomba.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.btnDesligarBomba.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnDesligarBomba.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDesligarBomba.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDesligarBomba.ForeColor = System.Drawing.Color.Black;
			this.btnDesligarBomba.Location = new System.Drawing.Point(176, 24);
			this.btnDesligarBomba.Name = "btnDesligarBomba";
			this.btnDesligarBomba.Size = new System.Drawing.Size(131, 29);
			this.btnDesligarBomba.TabIndex = 8;
			this.btnDesligarBomba.Text = "Desligar bomba";
			this.btnDesligarBomba.UseVisualStyleBackColor = false;
			this.btnDesligarBomba.Click += new System.EventHandler(this.BtnDesligarBombaClick);
			// 
			// btnLigarBomba
			// 
			this.btnLigarBomba.AutoSize = true;
			this.btnLigarBomba.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.btnLigarBomba.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
			this.btnLigarBomba.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLigarBomba.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLigarBomba.ForeColor = System.Drawing.Color.Black;
			this.btnLigarBomba.Location = new System.Drawing.Point(13, 24);
			this.btnLigarBomba.Name = "btnLigarBomba";
			this.btnLigarBomba.Size = new System.Drawing.Size(131, 29);
			this.btnLigarBomba.TabIndex = 7;
			this.btnLigarBomba.Text = "Ligar bomba";
			this.btnLigarBomba.UseVisualStyleBackColor = false;
			this.btnLigarBomba.Click += new System.EventHandler(this.BtnLigarBombaClick);
			// 
			// grpStatus
			// 
			this.grpStatus.Controls.Add(this.lblCondicao);
			this.grpStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.grpStatus.ForeColor = System.Drawing.Color.DarkSlateBlue;
			this.grpStatus.Location = new System.Drawing.Point(614, 70);
			this.grpStatus.Name = "grpStatus";
			this.grpStatus.Size = new System.Drawing.Size(268, 243);
			this.grpStatus.TabIndex = 3;
			this.grpStatus.TabStop = false;
			this.grpStatus.Text = "Status";
			// 
			// lblCondicao
			// 
			this.lblCondicao.AutoSize = true;
			this.lblCondicao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCondicao.ForeColor = System.Drawing.Color.Black;
			this.lblCondicao.Location = new System.Drawing.Point(6, 21);
			this.lblCondicao.Name = "lblCondicao";
			this.lblCondicao.Size = new System.Drawing.Size(114, 15);
			this.lblCondicao.TabIndex = 1;
			this.lblCondicao.Text = "Aguardando leituras";
			// 
			// grpEventos
			// 
			this.grpEventos.Controls.Add(this.lstEventos);
			this.grpEventos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.grpEventos.ForeColor = System.Drawing.Color.DarkSlateBlue;
			this.grpEventos.Location = new System.Drawing.Point(12, 319);
			this.grpEventos.Name = "grpEventos";
			this.grpEventos.Size = new System.Drawing.Size(870, 108);
			this.grpEventos.TabIndex = 4;
			this.grpEventos.TabStop = false;
			this.grpEventos.Text = "Eventos";
			// 
			// lstEventos
			// 
			this.lstEventos.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lstEventos.FormattingEnabled = true;
			this.lstEventos.HorizontalScrollbar = true;
			this.lstEventos.ItemHeight = 14;
			this.lstEventos.Location = new System.Drawing.Point(7, 25);
			this.lstEventos.Name = "lstEventos";
			this.lstEventos.Size = new System.Drawing.Size(857, 74);
			this.lstEventos.TabIndex = 0;
			// 
			// btnEmergencia
			// 
			this.btnEmergencia.AutoSize = true;
			this.btnEmergencia.BackColor = System.Drawing.Color.Red;
			this.btnEmergencia.FlatAppearance.BorderColor = System.Drawing.Color.Maroon;
			this.btnEmergencia.FlatAppearance.BorderSize = 2;
			this.btnEmergencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEmergencia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEmergencia.ForeColor = System.Drawing.Color.White;
			this.btnEmergencia.Location = new System.Drawing.Point(124, 451);
			this.btnEmergencia.Name = "btnEmergencia";
			this.btnEmergencia.Size = new System.Drawing.Size(201, 41);
			this.btnEmergencia.TabIndex = 8;
			this.btnEmergencia.Text = "PARADA DE EMERGÊNCIA";
			this.btnEmergencia.UseVisualStyleBackColor = false;
			this.btnEmergencia.Click += new System.EventHandler(this.BtnEmergenciaClick);
			// 
			// btnLimpar
			// 
			this.btnLimpar.AutoSize = true;
			this.btnLimpar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
			this.btnLimpar.FlatAppearance.BorderColor = System.Drawing.Color.Navy;
			this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLimpar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLimpar.ForeColor = System.Drawing.Color.Black;
			this.btnLimpar.Location = new System.Drawing.Point(404, 451);
			this.btnLimpar.Name = "btnLimpar";
			this.btnLimpar.Size = new System.Drawing.Size(131, 41);
			this.btnLimpar.TabIndex = 9;
			this.btnLimpar.Text = "Limpar";
			this.btnLimpar.UseVisualStyleBackColor = false;
			this.btnLimpar.Click += new System.EventHandler(this.BtnLimparClick);
			// 
			// btnSair
			// 
			this.btnSair.AutoSize = true;
			this.btnSair.BackColor = System.Drawing.SystemColors.ScrollBar;
			this.btnSair.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSair.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSair.ForeColor = System.Drawing.Color.Black;
			this.btnSair.Location = new System.Drawing.Point(620, 451);
			this.btnSair.Name = "btnSair";
			this.btnSair.Size = new System.Drawing.Size(131, 41);
			this.btnSair.TabIndex = 10;
			this.btnSair.Text = "Sair";
			this.btnSair.UseVisualStyleBackColor = false;
			this.btnSair.Click += new System.EventHandler(this.BtnSairClick);
			// 
			// MainForm
			// 
			this.AcceptButton = this.btnProcessar;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnSair;
			this.ClientSize = new System.Drawing.Size(916, 504);
			this.Controls.Add(this.btnSair);
			this.Controls.Add(this.btnLimpar);
			this.Controls.Add(this.btnEmergencia);
			this.Controls.Add(this.grpEventos);
			this.Controls.Add(this.grpStatus);
			this.Controls.Add(this.grpAcionamentos);
			this.Controls.Add(this.grpLeituras);
			this.Controls.Add(this.lblTitulo);
			this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Painel Tanque Industrial";
			this.grpLeituras.ResumeLayout(false);
			this.grpLeituras.PerformLayout();
			this.grpAcionamentos.ResumeLayout(false);
			this.grpAcionamentos.PerformLayout();
			this.grpStatus.ResumeLayout(false);
			this.grpStatus.PerformLayout();
			this.grpEventos.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
