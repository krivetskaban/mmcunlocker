using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using Fiddler;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

internal class _FDD0
{
}
public class _FDD1 : Form
{
	private string m__FDD0;

	private TextBox m__FDD1;

	public _FDD1(string _FDD0)
	{
		if (true)
		{
		}
		((Form)this)._002Ector();
		this.m__FDD0 = _FDD0;
		this._FDD0();
	}

	private void _FDD0()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected O, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected O, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		((Control)this).Text = "Активация Mimicry Unlocker";
		int num = 0;
		Panel val4 = default(Panel);
		Label val5 = default(Label);
		Button val3 = default(Button);
		Label val2 = default(Label);
		Button val = default(Button);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Form)this).Size = new Size(420, 230);
				num = 1;
				break;
			case 1:
				((Form)this).StartPosition = (FormStartPosition)1;
				num = 2;
				break;
			case 2:
				((Form)this).FormBorderStyle = (FormBorderStyle)3;
				num = 3;
				break;
			case 3:
				((Form)this).MaximizeBox = false;
				num = 4;
				break;
			case 4:
				((Form)this).MinimizeBox = false;
				num = 5;
				break;
			case 5:
				((Control)this).BackColor = Color.FromArgb(34, 36, 49);
				num = 6;
				break;
			case 6:
				val4 = new Panel
				{
					Size = new Size(420, 60),
					Dock = (DockStyle)1,
					BackColor = Color.FromArgb(57, 60, 74)
				};
				num = 7;
				break;
			case 7:
				val5 = new Label
				{
					Text = "Активация Mimicry Unlocker",
					Font = new Font("Calibri Light", 18f, (FontStyle)1),
					ForeColor = Color.White,
					AutoSize = false,
					Size = new Size(420, 60),
					TextAlign = (ContentAlignment)32
				};
				num = 8;
				break;
			case 8:
				((Control)val4).Controls.Add((Control)(object)val5);
				num = 9;
				break;
			case 9:
				((Control)this).Controls.Add((Control)(object)val4);
				num = 10;
				break;
			case 10:
				this.m__FDD1 = new TextBox
				{
					Text = this.m__FDD0,
					Font = new Font("Consolas", 10f),
					ForeColor = Color.White,
					BackColor = Color.FromArgb(57, 60, 74),
					ReadOnly = true,
					Size = new Size(290, 25),
					Location = new Point(20, 80)
				};
				num = 11;
				break;
			case 11:
				((Control)this).Controls.Add((Control)(object)this.m__FDD1);
				num = 12;
				break;
			case 12:
				val3 = new Button
				{
					Text = "Копировать",
					Font = new Font("Calibri", 10f),
					ForeColor = Color.FromArgb(34, 36, 49),
					BackColor = Color.FromArgb(78, 184, 206),
					FlatStyle = (FlatStyle)0,
					Size = new Size(90, 25),
					Location = new Point(310, 80)
				};
				num = 13;
				break;
			case 13:
				((Control)val3).Click += _FDD0;
				num = 14;
				break;
			case 14:
				((Control)this).Controls.Add((Control)(object)val3);
				num = 15;
				break;
			case 15:
				val2 = new Label
				{
					Text = "Скопируйте ключ и отправьте его автору для активации.",
					Font = new Font("Calibri", 10f),
					ForeColor = Color.White,
					AutoSize = true,
					Location = new Point(20, 120)
				};
				num = 16;
				break;
			case 16:
				((Control)this).Controls.Add((Control)(object)val2);
				num = 17;
				break;
			case 17:
				val = new Button
				{
					Text = "Закрыть",
					Font = new Font("Calibri", 12f),
					ForeColor = Color.FromArgb(34, 36, 49),
					BackColor = Color.FromArgb(234, 79, 82),
					FlatStyle = (FlatStyle)0,
					Size = new Size(100, 30),
					Location = new Point(160, 160)
				};
				num = 18;
				break;
			case 18:
				((Control)val).Click += _FDD1;
				num = 19;
				break;
			case 19:
				((Control)this).Controls.Add((Control)(object)val);
				num = 20;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Clipboard.SetText(this.m__FDD0);
		for (int num = 0; num == 0; num = 1)
		{
			MessageBox.Show("Ключ скопирован в буфер обмена.", "Скопировано", (MessageBoxButtons)0, (MessageBoxIcon)64);
		}
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}
}
public static class _FDD2
{
	public static string _FDD0()
	{
		string text = string.Empty;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 0:
				text += _FDD1();
				num = 1;
				break;
			case 1:
				text += _FDD2();
				num = 2;
				break;
			case 2:
				text += _FDD3();
				num = 3;
				break;
			default:
			{
				using SHA256 sHA = SHA256.Create();
				return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "").Substring(0, 32);
			}
			}
		}
	}

	private static string _FDD1()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string text = string.Empty;
		ManagementObjectEnumerator enumerator = new ManagementClass("win32_processor").GetInstances().GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				ManagementObject val = (ManagementObject)enumerator.Current;
				for (int num = 0; num == 0; num = 1)
				{
					text += ((ManagementBaseObject)val).Properties["processorID"].Value.ToString();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return text;
	}

	private static string _FDD2()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string text = string.Empty;
		ManagementObjectEnumerator enumerator = new ManagementClass("Win32_BIOS").GetInstances().GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				ManagementObject val = (ManagementObject)enumerator.Current;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						text += ((ManagementBaseObject)val).Properties["Manufacturer"].Value.ToString();
						num = 1;
						continue;
					case 1:
						text += ((ManagementBaseObject)val).Properties["SerialNumber"].Value.ToString();
						num = 2;
						continue;
					}
					break;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return text;
	}

	private static string _FDD3()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		string text = string.Empty;
		ManagementObjectEnumerator enumerator = new ManagementClass("Win32_DiskDrive").GetInstances().GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				ManagementObject val = (ManagementObject)enumerator.Current;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						text += ((ManagementBaseObject)val).Properties["Model"].Value.ToString();
						num = 1;
						continue;
					case 1:
						text += ((ManagementBaseObject)val).Properties["SerialNumber"].Value.ToString();
						num = 2;
						continue;
					}
					break;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return text;
	}

	public static bool _FDD4()
	{
		if (true)
		{
		}
		string value = _FDD0();
		using WebClient webClient = new WebClient();
		return webClient.DownloadString("https://pastebin.com/raw/P3eMuH2C").Contains(value);
	}

	public static bool _FDD0(_FDDF _FDD0)
	{
		if (true)
		{
		}
		if (_FDD0._FDDC())
		{
			return true;
		}
		return _FDD4();
	}
}
public class _FDD3 : Form
{
	private bool m__FDD0;

	private bool m__FDD1;

	private bool m__FDD2;

	private bool m__FDD3;

	private _FDD4 m__FDD4;

	private _FDD4 m__FDD5;

	private _FDD4 _FDD6;

	private _FDD4 _FDD7;

	private Button _FDD8;

	private ToolTip _FDD9;

	public bool _FDD0
	{
		get
		{
			return this.m__FDD0;
		}
		private set
		{
			this.m__FDD0 = value;
		}
	}

	public bool _FDD1
	{
		get
		{
			return this.m__FDD1;
		}
		private set
		{
			this.m__FDD1 = value;
		}
	}

	public bool _FDD2
	{
		get
		{
			return this.m__FDD2;
		}
		private set
		{
			this.m__FDD2 = value;
		}
	}

	public bool _FDD3
	{
		get
		{
			return this.m__FDD3;
		}
		private set
		{
			this.m__FDD3 = value;
		}
	}

	public _FDD3()
	{
		if (true)
		{
		}
		((Form)this)._002Ector();
		_FDD4();
		_FDD5();
	}

	private void _FDD4()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		((Control)this).SuspendLayout();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this).Text = "Выберите патчи";
				num = 1;
				break;
			case 1:
				((Form)this).ClientSize = new Size(300, 220);
				num = 2;
				break;
			case 2:
				((Form)this).FormBorderStyle = (FormBorderStyle)3;
				num = 3;
				break;
			case 3:
				((Form)this).StartPosition = (FormStartPosition)4;
				num = 4;
				break;
			case 4:
				((Form)this).MaximizeBox = false;
				num = 5;
				break;
			case 5:
				((Form)this).MinimizeBox = false;
				num = 6;
				break;
			case 6:
				((Control)this).BackColor = Color.FromArgb(15, 5, 30);
				num = 7;
				break;
			case 7:
				((Control)this).ForeColor = Color.FromArgb(200, 150, 255);
				num = 8;
				break;
			case 8:
				((Control)this).DoubleBuffered = true;
				num = 9;
				break;
			case 9:
				((Control)this).Paint += new PaintEventHandler(_FDD0);
				num = 10;
				break;
			case 10:
				this.m__FDD4 = _FDD0("SpeedHack (?)", 20);
				num = 11;
				break;
			case 11:
				this.m__FDD5 = _FDD0("Бессмертие (?)", 55);
				num = 12;
				break;
			case 12:
				_FDD6 = _FDD0("Максимум урона (?)", 90);
				num = 13;
				break;
			case 13:
				_FDD7 = _FDD0("Спавн оружия (?)", 125);
				num = 14;
				break;
			case 14:
				_FDD8 = new Button
				{
					Text = "Продолжить",
					Location = new Point(100, 180),
					Size = new Size(105, 30),
					BackColor = Color.FromArgb(100, 0, 200),
					FlatStyle = (FlatStyle)0,
					Font = new Font("Arial", 10f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 230, 0)
				};
				num = 15;
				break;
			case 15:
				((ButtonBase)_FDD8).FlatAppearance.BorderSize = 0;
				num = 16;
				break;
			case 16:
				((Control)_FDD8).Click += _FDD0;
				num = 17;
				break;
			case 17:
				((Control)this).Controls.AddRange((Control[])(object)new Control[5]
				{
					this.m__FDD4,
					this.m__FDD5,
					_FDD6,
					_FDD7,
					(Control)_FDD8
				});
				num = 18;
				break;
			case 18:
				((Control)this).ResumeLayout(false);
				num = 19;
				break;
			case 19:
				((Control)this).PerformLayout();
				num = 20;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, Color.FromArgb(15, 5, 30), Color.FromArgb(40, 20, 60), 90f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private _FDD4 _FDD0(string _FDD0, int _FDD1)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (true)
		{
		}
		_FDD4 obj = new _FDD4();
		((Control)obj).Text = _FDD0;
		((Control)obj).Location = new Point(20, _FDD1);
		((Control)obj).Size = new Size(260, 30);
		((Control)obj).Font = new Font("Arial", 10f);
		((Control)obj).ForeColor = Color.FromArgb(200, 150, 255);
		return obj;
	}

	private void _FDD5()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		_FDD9 = new ToolTip();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				_FDD9.SetToolTip((Control)(object)this.m__FDD4, "Существенно увеличивает скорость передвижения персонажа");
				num = 1;
				break;
			case 1:
				_FDD9.SetToolTip((Control)(object)this.m__FDD5, "Делает вашего персонажа неуязвимым");
				num = 2;
				break;
			case 2:
				_FDD9.SetToolTip((Control)(object)_FDD6, "Увеличивает урон оружия до максимума");
				num = 3;
				break;
			case 3:
				_FDD9.SetToolTip((Control)(object)_FDD7, "Позволяет спавнить любое оружие, у стендов с оружием, по нажатию клавиши Y. Вы должны быть создателем комнаты!");
				num = 4;
				break;
			case 4:
				_FDD9.OwnerDraw = true;
				num = 5;
				break;
			case 5:
				_FDD9.BackColor = Color.FromArgb(40, 30, 70);
				num = 6;
				break;
			case 6:
				_FDD9.ForeColor = Color.FromArgb(200, 150, 255);
				num = 7;
				break;
			case 7:
				_FDD9.Draw += new DrawToolTipEventHandler(_FDD0);
				num = 8;
				break;
			case 8:
				_FDD9.Popup += new PopupEventHandler(_FDD0);
				num = 9;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, PopupEventArgs _FDD1)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		ToolTip val = (ToolTip)((_FDD0 is ToolTip) ? _FDD0 : null);
		int num = 0;
		string toolTip = default(string);
		while (true)
		{
			if (num == 0)
			{
				if (val != null)
				{
					toolTip = val.GetToolTip(_FDD1.AssociatedControl);
					num = 1;
					continue;
				}
				break;
			}
			Graphics val2 = ((Control)this).CreateGraphics();
			try
			{
				SizeF sizeF = val2.MeasureString(toolTip, new Font("Arial", 9f), 300);
				for (int num2 = 0; num2 == 0; num2 = 1)
				{
					_FDD1.ToolTipSize = new Size((int)Math.Ceiling(sizeF.Width) + 20, (int)Math.Ceiling(sizeF.Height) + 20);
				}
				break;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	private void _FDD0(object _FDD0, DrawToolTipEventArgs _FDD1)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0157: Expected O, but got Unknown
		_FDD1.Graphics.FillRectangle((Brush)new SolidBrush(Color.FromArgb(40, 30, 70)), _FDD1.Bounds);
		for (int num = 0; num == 0; num = 1)
		{
			_FDD1.Graphics.DrawRectangle(new Pen(Color.FromArgb(100, 0, 200)), new Rectangle(_FDD1.Bounds.X, _FDD1.Bounds.Y, _FDD1.Bounds.Width - 1, _FDD1.Bounds.Height - 1));
		}
		StringFormat val = new StringFormat();
		try
		{
			val.Alignment = (StringAlignment)0;
			int num2 = 0;
			Rectangle rectangle = default(Rectangle);
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 0:
					val.LineAlignment = (StringAlignment)0;
					num2 = 1;
					break;
				case 1:
					val.Trimming = (StringTrimming)0;
					num2 = 2;
					break;
				case 2:
					rectangle = new Rectangle(_FDD1.Bounds.X + 10, _FDD1.Bounds.Y + 10, _FDD1.Bounds.Width - 20, _FDD1.Bounds.Height - 20);
					num2 = 3;
					break;
				case 3:
					_FDD1.Graphics.DrawString(_FDD1.ToolTipText, new Font("Arial", 9f), (Brush)new SolidBrush(Color.FromArgb(200, 150, 255)), (RectangleF)rectangle, val);
					num2 = 4;
					break;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		this._FDD0 = this.m__FDD4._FDD0;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this._FDD1 = this.m__FDD5._FDD0;
				num = 1;
				break;
			case 1:
				_FDD2 = _FDD6._FDD0;
				num = 2;
				break;
			case 2:
				_FDD3 = _FDD7._FDD0;
				num = 3;
				break;
			case 3:
				if (!this._FDD0 && !this._FDD1 && !_FDD2 && !_FDD3)
				{
					MessageBox.Show("Ни один патч не выбран. Отметьте патчи или закройте окно, если передумали.", "Предупреждение", (MessageBoxButtons)0, (MessageBoxIcon)48);
					num = 4;
				}
				else
				{
					((Form)this).DialogResult = (DialogResult)1;
					num = 5;
				}
				break;
			case 4:
				return;
			case 5:
				((Form)this).Close();
				num = 6;
				break;
			}
		}
	}
}
public class _FDD4 : Control
{
	private bool m__FDD0;

	private Rectangle m__FDD1;

	private Timer _FDD2;

	private float _FDD3;

	private bool m__FDD4;

	public bool _FDD0
	{
		get
		{
			return this.m__FDD0;
		}
		set
		{
			this.m__FDD0 = value;
		}
	}

	public _FDD4()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (true)
		{
		}
		_FDD3 = 1f;
		((Control)this)._002Ector();
		((Control)this).SetStyle((ControlStyles)139266, true);
		((Control)this).DoubleBuffered = true;
		this._FDD0 = false;
		_FDD2 = new Timer
		{
			Interval = 16
		};
		_FDD2.Tick += _FDD0;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		((Control)this).OnPaint(e);
		int num = 0;
		Graphics graphics = default(Graphics);
		int x = default(int);
		Rectangle rectangle2 = default(Rectangle);
		Rectangle rectangle = default(Rectangle);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				graphics = e.Graphics;
				num = 1;
				break;
			case 1:
				graphics.SmoothingMode = (SmoothingMode)4;
				num = 2;
				break;
			case 2:
				this.m__FDD1 = new Rectangle(((Control)this).Width - 40 - 5, (((Control)this).Height - 20) / 2, 40, 20);
				num = 3;
				break;
			case 3:
			{
				GraphicsPath val = new GraphicsPath();
				try
				{
					val.AddArc(this.m__FDD1.X, this.m__FDD1.Y, 20, 20, 90f, 180f);
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 0:
							val.AddArc(this.m__FDD1.Right - 20, this.m__FDD1.Y, 20, 20, 270f, 180f);
							num2 = 1;
							continue;
						case 1:
							val.CloseFigure();
							num2 = 2;
							continue;
						default:
						{
							LinearGradientBrush val2 = new LinearGradientBrush(this.m__FDD1, this._FDD0 ? Color.FromArgb(0, 150, 255) : Color.FromArgb(80, 0, 120), this._FDD0 ? Color.FromArgb(100, 0, 200) : Color.FromArgb(40, 0, 60), 45f);
							try
							{
								graphics.FillPath((Brush)(object)val2, val);
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
							break;
						}
						}
						break;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				x = (this._FDD0 ? (this.m__FDD1.Right - 20) : this.m__FDD1.X);
				num = 4;
				break;
			}
			case 4:
				if (m__FDD4)
				{
					x = (int)((float)this.m__FDD1.X + (float)(this.m__FDD1.Right - 20 - this.m__FDD1.X) * _FDD3);
					num = 5;
					break;
				}
				goto case 6;
			case 5:
				if (this._FDD0)
				{
					x = this.m__FDD1.X + (int)((float)(this.m__FDD1.Right - 20 - this.m__FDD1.X) * _FDD3);
					num = 6;
					break;
				}
				x = this.m__FDD1.Right - 20 - (int)((float)(this.m__FDD1.Right - 20 - this.m__FDD1.X) * _FDD3);
				goto case 6;
			case 6:
				rectangle2 = new Rectangle(x, this.m__FDD1.Y, 20, 20);
				num = 7;
				break;
			case 7:
				graphics.FillEllipse((Brush)new SolidBrush(Color.FromArgb(255, 50, 50)), rectangle2);
				num = 8;
				break;
			case 8:
				rectangle = new Rectangle(5, 0, ((Control)this).Width - 40 - 15, ((Control)this).Height);
				num = 9;
				break;
			case 9:
				TextRenderer.DrawText((IDeviceContext)(object)graphics, ((Control)this).Text, ((Control)this).Font, rectangle, ((Control)this).ForeColor, (TextFormatFlags)4);
				num = 10;
				break;
			}
		}
	}

	protected override void OnClick(EventArgs e)
	{
		this._FDD0 = !this._FDD0;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				_FDD1();
				num = 1;
				break;
			case 1:
				((Control)this).OnClick(e);
				num = 2;
				break;
			}
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		((Control)this).Cursor = (this.m__FDD1.Contains(e.Location) ? Cursors.Hand : Cursors.Default);
		for (int num = 0; num == 0; num = 1)
		{
			((Control)this).OnMouseMove(e);
		}
	}

	private void _FDD1()
	{
		_FDD3 = 0f;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				m__FDD4 = true;
				num = 1;
				break;
			case 1:
				_FDD2.Start();
				num = 2;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		_FDD3 += 0.1f;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				if (_FDD3 >= 1f)
				{
					_FDD3 = 1f;
					num = 1;
					continue;
				}
				break;
			case 1:
				m__FDD4 = false;
				num = 2;
				continue;
			case 2:
				_FDD2.Stop();
				break;
			}
			((Control)this).Invalidate();
			num = 3;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			((Component)(object)_FDD2)?.Dispose();
		}
		do
		{
			((Control)this).Dispose(disposing);
		}
		while (1 == 0);
	}
}
public class _FDD5
{
	public delegate void _FDD0(string token);

	private string m__FDD0;

	private readonly _FDDF m__FDD1;

	private _FDD0 m__FDD2;

	private readonly System.Timers.Timer m__FDD3;

	private bool _FDD4;

	public event _FDD0 _FDD0
	{
		add
		{
			_FDD0 obj = this.m__FDD2;
			_FDD0 obj2;
			_FDD0 value2 = default(_FDD0);
			do
			{
				obj2 = obj;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						value2 = (_FDD0)Delegate.Combine(obj2, value);
						num = 1;
						continue;
					case 1:
						obj = Interlocked.CompareExchange(ref this.m__FDD2, value2, obj2);
						num = 2;
						continue;
					}
					break;
				}
			}
			while ((object)obj != obj2);
		}
		remove
		{
			_FDD0 obj = this.m__FDD2;
			_FDD0 obj2;
			_FDD0 value2 = default(_FDD0);
			do
			{
				obj2 = obj;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						value2 = (_FDD0)Delegate.Remove(obj2, value);
						num = 1;
						continue;
					case 1:
						obj = Interlocked.CompareExchange(ref this.m__FDD2, value2, obj2);
						num = 2;
						continue;
					}
					break;
				}
			}
			while ((object)obj != obj2);
		}
	}

	public _FDD5(_FDDF _FDD0)
	{
		if (true)
		{
		}
		this._FDD0 = string.Empty;
		base._002Ector();
		this.m__FDD1 = _FDD0;
		this.m__FDD3 = new System.Timers.Timer(1000.0);
		this.m__FDD3.Elapsed += this._FDD0;
		this.m__FDD3.AutoReset = true;
		this.m__FDD3.Start();
	}

	public string _FDD0()
	{
		return this._FDD0;
	}

	public bool _FDD1()
	{
		if (true)
		{
		}
		if (!CertMaker.rootCertExists())
		{
			if (!CertMaker.createRootCert())
			{
				return false;
			}
			if (!CertMaker.trustRootCert())
			{
				return false;
			}
		}
		return true;
	}

	public void _FDD2()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (_FDD4)
		{
			return;
		}
		FiddlerApplication.BeforeRequest += new SessionStateHandler(_FDD0);
		int num = 0;
		FiddlerCoreStartupFlags val = default(FiddlerCoreStartupFlags);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				FiddlerApplication.BeforeResponse += new SessionStateHandler(_FDD1);
				num = 1;
				break;
			case 1:
				val = (FiddlerCoreStartupFlags)691;
				num = 2;
				break;
			case 2:
				CONFIG.IgnoreServerCertErrors = true;
				num = 3;
				break;
			case 3:
				FiddlerApplication.Startup(8888, val);
				num = 4;
				break;
			case 4:
				_FDD4 = true;
				num = 5;
				break;
			}
		}
	}

	public void _FDD3()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (!_FDD4)
		{
			return;
		}
		FiddlerApplication.BeforeRequest -= new SessionStateHandler(_FDD0);
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				FiddlerApplication.BeforeResponse -= new SessionStateHandler(_FDD1);
				num = 1;
				break;
			case 1:
				FiddlerApplication.Shutdown();
				num = 2;
				break;
			case 2:
				_FDD4 = false;
				num = 3;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, ElapsedEventArgs _FDD1)
	{
		bool flag = Process.GetProcessesByName("Mimicry").Length != 0;
		int num = 0;
		while (true)
		{
			if (num != 0)
			{
				return;
			}
			if (!flag || _FDD4)
			{
				break;
			}
			_FDD2();
			num = 1;
		}
		if (!flag && _FDD4)
		{
			_FDD3();
		}
	}

	private void _FDD0(Session _FDD0)
	{
		if (_FDD0.hostname.ToLower().Contains("playfabapi.com"))
		{
			_FDD0.bBufferResponse = true;
			int num = 0;
			string text = default(string);
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 0:
					if (((HTTPHeaders)_FDD0.oRequest.headers).Exists("X-Authorization"))
					{
						text = ((HTTPHeaders)_FDD0.oRequest.headers)["X-Authorization"];
						num = 1;
						break;
					}
					return;
				case 1:
					if (!string.IsNullOrEmpty(text) && text != this._FDD0)
					{
						this._FDD0 = text;
						num = 2;
						break;
					}
					return;
				case 2:
				{
					_FDD0 obj = this.m__FDD2;
					if (obj == null)
					{
						num = 3;
						break;
					}
					obj(this._FDD0);
					num = 4;
					break;
				}
				case 3:
					return;
				}
			}
		}
		_FDD0.Ignore();
	}

	private void _FDD1(Session _FDD0)
	{
		if (!_FDD0.hostname.ToLower().Contains("playfabapi.com"))
		{
			return;
		}
		if (_FDD0.fullUrl.Contains("/Client/LoginWithCustomID"))
		{
			string responseBodyAsString = _FDD0.GetResponseBodyAsString();
			int num = 0;
			string text = default(string);
			while (true)
			{
				switch (num)
				{
				case 0:
					text = _FDD2(responseBodyAsString);
					num = 1;
					continue;
				case 1:
					if (!string.IsNullOrEmpty(text) && text != this._FDD0)
					{
						this._FDD0 = text;
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					_FDD0 obj = this.m__FDD2;
					if (obj == null)
					{
						num = 3;
						continue;
					}
					obj(this._FDD0);
					break;
				}
				}
				break;
			}
		}
		if (_FDD0.fullUrl.Contains("/Client/GetUserInventory"))
		{
			try
			{
				string text2 = _FDD3("POSTMonitor.mimicry.json");
				for (int num2 = 0; num2 == 0; num2 = 1)
				{
					if (this.m__FDD1._FDD8)
					{
						text2 = this._FDD0(text2);
					}
					_FDD0.utilSetResponseBody(text2);
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (!_FDD0.fullUrl.Contains("/Client/ExecuteCloudScript") || !_FDD0.GetRequestBodyAsString().Contains("FunctionName\":\"setCurrentSkin\""))
		{
			return;
		}
		try
		{
			string text3 = _FDD3("POSTMonitor.setskin.json");
			for (int num3 = 0; num3 == 0; num3 = 1)
			{
				_FDD0.utilSetResponseBody(text3);
			}
		}
		catch (Exception)
		{
		}
	}

	private string _FDD0(string _FDD0)
	{
		string result = default(string);
		try
		{
			int num = _FDD0.LastIndexOf("]", _FDD0.IndexOf("\"VirtualCurrency\""));
			int num2 = 0;
			string text3 = default(string);
			while (true)
			{
				switch (num2)
				{
				case 0:
					if (num == -1)
					{
						result = _FDD0;
						num2 = 1;
					}
					else if (_FDD0.Contains("\"ItemId\":\"HoodieEdward\""))
					{
						result = _FDD0;
						num2 = 2;
					}
					else
					{
						text3 = "      {\r\n        \"ItemId\": \"HoodieEdward\",\r\n        \"ItemInstanceId\": \"FEE17AB14FE9EA3C\",\r\n        \"PurchaseDate\": \"2023-02-26T21:53:12.758Z\",\r\n        \"Annotation\": \"Granted via Server (purchase)\",\r\n        \"CatalogVersion\": \"1\",\r\n        \"UnitPrice\": 0\r\n      }";
						num2 = 3;
					}
					continue;
				case 1:
					break;
				case 2:
					break;
				case 3:
				{
					string text = _FDD0.Substring(0, num);
					string text2 = _FDD0.Substring(num);
					if (!text.TrimEnd(Array.Empty<char>()).EndsWith("["))
					{
						text3 = "," + text3;
					}
					result = text + text3 + text2;
					num2 = 4;
					continue;
				}
				}
				break;
			}
		}
		catch (Exception)
		{
			do
			{
				result = _FDD0;
			}
			while (1 == 0);
		}
		return result;
	}

	private string[] _FDD1(string _FDD0)
	{
		List<string> list = new List<string>();
		int num = 0;
		int num3 = default(int);
		int num2 = default(int);
		bool flag2 = default(bool);
		bool flag = default(bool);
		int num4 = default(int);
		char c = default(char);
		string item = default(string);
		while (true)
		{
			switch (num)
			{
			case 0:
				num3 = 0;
				num = 1;
				continue;
			case 1:
				num2 = -1;
				num = 2;
				continue;
			case 2:
				flag2 = false;
				num = 3;
				continue;
			case 3:
				flag = false;
				num = 4;
				continue;
			case 4:
				num4 = 0;
				num = 5;
				continue;
			case 6:
				if (flag)
				{
					flag = false;
					num = 7;
					continue;
				}
				switch (c)
				{
				case '\\':
					flag = true;
					num = 8;
					continue;
				case '"':
					flag2 = !flag2;
					num = 9;
					continue;
				}
				if (!flag2)
				{
					switch (c)
					{
					case '{':
						if (num3 == 0)
						{
							num2 = num4;
						}
						num3++;
						num = 10;
						continue;
					case '}':
						num3--;
						num = 11;
						continue;
					}
				}
				goto case 7;
			case 11:
				if (num3 == 0 && num2 >= 0)
				{
					item = _FDD0.Substring(num2, num4 - num2 + 1);
					num = 12;
					continue;
				}
				goto case 7;
			case 12:
				list.Add(item);
				num = 13;
				continue;
			default:
				num2 = -1;
				goto case 7;
			case 7:
			case 8:
			case 9:
			case 10:
				num4++;
				break;
			case 5:
				break;
			}
			if (num4 >= _FDD0.Length)
			{
				break;
			}
			c = _FDD0[num4];
			num = 6;
		}
		return list.ToArray();
	}

	private string _FDD2(string _FDD0)
	{
		string text = "\"SessionTicket\":\"";
		int num = 0;
		int num3 = default(int);
		int num2 = default(int);
		while (true)
		{
			switch (num)
			{
			case 0:
				num3 = _FDD0.IndexOf(text);
				num = 1;
				break;
			case 1:
				if (num3 == -1)
				{
					return null;
				}
				num3 += text.Length;
				num = 2;
				break;
			case 2:
				num2 = _FDD0.IndexOf("\"", num3);
				num = 3;
				break;
			default:
				if (num2 == -1)
				{
					return null;
				}
				return _FDD0.Substring(num3, num2 - num3);
			}
		}
	}

	private string _FDD3(string _FDD0)
	{
		if (true)
		{
		}
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(_FDD0);
		if (stream == null)
		{
			throw new Exception("Ресурс " + _FDD0 + " не найден.");
		}
		using StreamReader streamReader = new StreamReader(stream);
		return streamReader.ReadToEnd();
	}
}
public class _FDD6
{
	private _FDDF m__FDD0;

	public _FDD6(_FDDF _FDD0)
	{
		if (true)
		{
		}
		base._002Ector();
		this.m__FDD0 = _FDD0;
	}

	public void _FDD0()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (_FDD1())
		{
			return;
		}
		try
		{
			Process.Start("steam://rungameid/1804170");
		}
		catch (Exception ex)
		{
			for (int num = 0; num == 0; num = 1)
			{
				MessageBox.Show("Не удалось запустить игру: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
			}
		}
	}

	public bool _FDD1()
	{
		if (true)
		{
		}
		return Process.GetProcessesByName("Mimicry").Length != 0;
	}

	public void _FDD2()
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("Mimicry");
			int i = default(int);
			for (int num = 0; num == 0; num = 1)
			{
				i = 0;
			}
			for (; i < processesByName.Length; i++)
			{
				Process process = processesByName[i];
				try
				{
					if (!process.HasExited)
					{
						process.Kill();
					}
				}
				catch (Win32Exception)
				{
				}
				catch (InvalidOperationException)
				{
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public bool _FDD0(string _FDD0)
	{
		if (true)
		{
		}
		if (File.Exists(Path.Combine(_FDD0, "Mimicry.exe")))
		{
			return Directory.Exists(Path.Combine(_FDD0, "Mimicry_Data"));
		}
		return false;
	}

	public void _FDD3()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		string sourceFileName = Path.Combine(Application.StartupPath, "PlayFab.dll");
		string destFileName = Path.Combine(this.m__FDD0._FDD2, "Mimicry_Data", "Managed", "PlayFab.dll");
		try
		{
			File.Copy(sourceFileName, destFileName, overwrite: true);
		}
		catch (Exception ex)
		{
			for (int num = 0; num == 0; num = 1)
			{
				MessageBox.Show("Не удалось пропатчить PlayFab.dll: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
			}
		}
	}

	public string _FDD4()
	{
		return this.m__FDD0._FDD2;
	}
}
public class _FDD7 : Form
{
	[StructLayout(LayoutKind.Auto)]
	private struct _FDD0 : IAsyncStateMachine
	{
		public int _FDD0;

		public AsyncTaskMethodBuilder _FDD1;

		public _FDD7 _FDD2;

		private _FDD3 _FDD3;

		private TaskAwaiter<bool> _FDD4;

		private void _FDD0()
		{
			int num = this._FDD0;
			int num2 = 0;
			TaskAwaiter<bool> awaiter = default(TaskAwaiter<bool>);
			bool result = default(bool);
			while (true)
			{
				switch (num2)
				{
				case 0:
				{
					_FDD7 obj = _FDD2;
					try
					{
						int num3;
						if (num != 0)
						{
							_FDD3 = new _FDD3();
							num3 = 0;
						}
						else
						{
							awaiter = _FDD4;
							num3 = 6;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								_FDD3._FDD1 = obj;
								num3 = 1;
								continue;
							case 1:
								awaiter = obj._FDD8().GetAwaiter();
								num3 = 2;
								continue;
							case 2:
								if (!awaiter.IsCompleted)
								{
									num = (this._FDD0 = 0);
									num3 = 3;
									continue;
								}
								goto IL_00e6;
							case 3:
								_FDD4 = awaiter;
								num3 = 4;
								continue;
							case 4:
								_FDD1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								num3 = 5;
								continue;
							case 5:
								return;
							case 6:
								_FDD4 = default(TaskAwaiter<bool>);
								num3 = 7;
								continue;
							case 7:
								num = (this._FDD0 = -1);
								goto IL_00e6;
							case 8:
								_FDD3._FDD0 = result;
								num3 = 9;
								continue;
							case 9:
								{
									((Control)obj).Invoke((Delegate)new Action(_FDD3._FDD0));
									num3 = 10;
									continue;
								}
								IL_00e6:
								result = awaiter.GetResult();
								num3 = 8;
								continue;
							}
							break;
						}
					}
					catch (Exception exception)
					{
						int num4 = 0;
						while (true)
						{
							switch (num4)
							{
							default:
								return;
							case 0:
								this._FDD0 = -2;
								num4 = 1;
								break;
							case 1:
								_FDD3 = null;
								num4 = 2;
								break;
							case 2:
								_FDD1.SetException(exception);
								num4 = 3;
								break;
							}
						}
					}
					this._FDD0 = -2;
					num2 = 1;
					break;
				}
				case 1:
					_FDD3 = null;
					num2 = 2;
					break;
				default:
					_FDD1.SetResult();
					return;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ﷐
			this._FDD0();
		}

		private void _FDD0(IAsyncStateMachine _FDD0)
		{
			_FDD1.SetStateMachine(_FDD0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _FDD0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ﷐
			this._FDD0(_FDD0);
		}
	}

	private sealed class _FDD1
	{
		public Button _FDD0;

		public Button _FDD1;

		public Panel _FDD2;

		public _FDD7 _FDD3;

		internal void _FDD0(object _FDD0, EventArgs _FDD1)
		{
			((Control)this._FDD0).BackColor = Color.FromArgb(80, 0, 120);
			for (int num = 0; num == 0; num = 1)
			{
				((Control)this._FDD0).ForeColor = Color.FromArgb(255, 230, 0);
			}
		}

		internal void _FDD1(object _FDD0, EventArgs _FDD1)
		{
			((Control)this._FDD0).BackColor = Color.FromArgb(60, 0, 100);
			for (int num = 0; num == 0; num = 1)
			{
				((Control)this._FDD0).ForeColor = Color.FromArgb(200, 150, 255);
			}
		}

		internal void _FDD2(object _FDD0, EventArgs _FDD1)
		{
			((Control)this._FDD1).BackColor = Color.FromArgb(180, 0, 0);
			for (int num = 0; num == 0; num = 1)
			{
				((Control)this._FDD1).ForeColor = Color.White;
			}
		}

		internal void _FDD3(object _FDD0, EventArgs _FDD1)
		{
			((Control)this._FDD1).BackColor = Color.FromArgb(60, 0, 100);
			for (int num = 0; num == 0; num = 1)
			{
				((Control)this._FDD1).ForeColor = Color.FromArgb(200, 150, 255);
			}
		}

		internal void _FDD4(object _FDD0, EventArgs _FDD1)
		{
			if (true)
			{
			}
			((Control)this._FDD2).Location = new Point(((Control)this._FDD3).Width - 64, 0);
		}

		internal void _FDD5(object _FDD0, EventArgs _FDD1)
		{
			if (true)
			{
			}
			((Control)this._FDD2).Location = new Point(((Control)this._FDD3).Width - 64, 0);
		}
	}

	private sealed class _FDD2
	{
		public _FDD7 _FDD0;

		public object _FDD1;

		public EventArgs _FDD2;

		internal void _FDD0()
		{
			if (true)
			{
			}
			this._FDD0._FDD3(_FDD1, _FDD2);
		}
	}

	private sealed class _FDD3
	{
		public bool _FDD0;

		public _FDD7 _FDD1;

		internal void _FDD0()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected O, but got Unknown
			_FDD1._FDD7();
			int num = 0;
			ContextMenu val2 = default(ContextMenu);
			MenuItem val = default(MenuItem);
			MenuItem val3 = default(MenuItem);
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 0:
					if (!this._FDD0)
					{
						Application.Exit();
					}
					val2 = new ContextMenu();
					num = 1;
					break;
				case 1:
					val = new MenuItem("Копировать PlayFabID");
					num = 2;
					break;
				case 2:
					val.Click += _FDD1._FDDF;
					num = 3;
					break;
				case 3:
					val3 = new MenuItem("Открыть профиль Steam");
					num = 4;
					break;
				case 4:
					val3.Click += _FDD1._FDE0;
					num = 5;
					break;
				case 5:
					((Menu)val2).MenuItems.Add(val);
					num = 6;
					break;
				case 6:
					((Menu)val2).MenuItems.Add(val3);
					num = 7;
					break;
				case 7:
					((Control)_FDD1.m__FDDF).ContextMenu = val2;
					num = 8;
					break;
				case 8:
					if (!string.IsNullOrEmpty(_FDD1.m__FDDA._FDD0()))
					{
						_FDD1._FDD3();
						num = 9;
					}
					else
					{
						_FDD1._FDE7 = "Ожидание авторизации";
						num = 10;
					}
					break;
				case 9:
					return;
				case 10:
					((Control)_FDD1.m__FDE0).Text = _FDD1._FDE7;
					num = 11;
					break;
				case 11:
					_FDD1._FDE5.Interval = 1000;
					num = 12;
					break;
				case 12:
					_FDD1._FDE5.Start();
					num = 13;
					break;
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _FDD4 : IAsyncStateMachine
	{
		public int _FDD0;

		public AsyncVoidMethodBuilder _FDD1;

		public _FDD7 _FDD2;

		private HttpClientHandler _FDD3;

		private HttpClient _FDD4;

		private HttpResponseMessage _FDD5;

		private TaskAwaiter<HttpResponseMessage> _FDD6;

		private TaskAwaiter<string> _FDD7;

		private void _FDD0()
		{
			//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected O, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected O, but got Unknown
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Expected O, but got Unknown
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			int num = this._FDD0;
			string text = default(string);
			TaskAwaiter<string> awaiter = default(TaskAwaiter<string>);
			TaskAwaiter<HttpResponseMessage> awaiter2 = default(TaskAwaiter<HttpResponseMessage>);
			StringContent val = default(StringContent);
			HttpResponseMessage result2 = default(HttpResponseMessage);
			string result = default(string);
			for (int num2 = 0; num2 == 0; num2 = 1)
			{
				_FDD7 obj = _FDD2;
				try
				{
					if ((uint)num <= 1u)
					{
						goto IL_011b;
					}
					text = obj.m__FDDA._FDD0();
					int num3 = 0;
					while (true)
					{
						switch (num3)
						{
						case 0:
							if (string.IsNullOrEmpty(text))
							{
								obj._FDE7 = "Ожидание авторизации";
								num3 = 1;
							}
							else
							{
								obj._FDE5.Stop();
								num3 = 5;
							}
							continue;
						case 1:
							((Control)obj.m__FDE0).Text = obj._FDE7;
							num3 = 2;
							continue;
						case 2:
							obj._FDE5.Interval = 1000;
							num3 = 3;
							continue;
						case 3:
							obj._FDE5.Start();
							num3 = 4;
							continue;
						case 4:
							goto end_IL_0030;
						case 5:
							((Control)obj._FDE2).Enabled = false;
							num3 = 6;
							continue;
						case 6:
							obj._FDE7 = "Загрузка списка";
							num3 = 7;
							continue;
						case 7:
							((Control)obj.m__FDE0).Text = obj._FDE7;
							num3 = 8;
							continue;
						case 8:
							obj._FDE5.Interval = 500;
							num3 = 9;
							continue;
						default:
							obj._FDE5.Start();
							break;
						}
						goto IL_011b;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0019;
					IL_011b:
					try
					{
						if ((uint)num > 1u)
						{
							_FDD3 = new HttpClientHandler
							{
								AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
							};
						}
						try
						{
							if ((uint)num > 1u)
							{
								_FDD4 = new HttpClient((HttpMessageHandler)(object)_FDD3);
							}
							try
							{
								int num4;
								if (num != 0)
								{
									if (num != 1)
									{
										((HttpHeaders)_FDD4.DefaultRequestHeaders).Add("X-Authorization", text);
										num4 = 0;
									}
									else
									{
										awaiter = _FDD7;
										num4 = 18;
									}
								}
								else
								{
									awaiter2 = _FDD6;
									num4 = 10;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										goto end_IL_016d;
									case 0:
										((HttpHeaders)_FDD4.DefaultRequestHeaders).Add("User-Agent", "UnityPlayer/2022.3.34f1 (UnityWebRequest/1.0, libcurl/8.5.0-DEV)");
										num4 = 1;
										continue;
									case 1:
										((HttpHeaders)_FDD4.DefaultRequestHeaders).Add("Accept", "*/*");
										num4 = 2;
										continue;
									case 2:
										((HttpHeaders)_FDD4.DefaultRequestHeaders).Add("Accept-Encoding", "deflate, gzip");
										num4 = 3;
										continue;
									case 3:
										((HttpHeaders)_FDD4.DefaultRequestHeaders).Add("X-Unity-Version", "2022.3.34f1");
										num4 = 4;
										continue;
									case 4:
										val = new StringContent("{\"CustomTags\":null,\"IncludeFacebookFriends\":null,\"IncludeSteamFriends\":null,\"ProfileConstraints\":null,\"XboxToken\":null,\"AuthenticationContext\":null}", Encoding.UTF8, "application/json");
										num4 = 5;
										continue;
									case 5:
										awaiter2 = _FDD4.PostAsync("https://43055.playfabapi.com/Client/GetFriendsList?sdk=UnitySDK-2.130.220406", (HttpContent)(object)val).GetAwaiter();
										num4 = 6;
										continue;
									case 6:
										if (!awaiter2.IsCompleted)
										{
											num = (this._FDD0 = 0);
											num4 = 7;
											continue;
										}
										goto IL_02ff;
									case 7:
										_FDD6 = awaiter2;
										num4 = 8;
										continue;
									case 8:
										_FDD1.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										num4 = 9;
										continue;
									case 9:
										return;
									case 10:
										_FDD6 = default(TaskAwaiter<HttpResponseMessage>);
										num4 = 11;
										continue;
									case 11:
										num = (this._FDD0 = -1);
										goto IL_02ff;
									case 12:
										_FDD5 = result2;
										num4 = 13;
										continue;
									case 13:
										awaiter = _FDD5.Content.ReadAsStringAsync().GetAwaiter();
										num4 = 14;
										continue;
									case 14:
										if (!awaiter.IsCompleted)
										{
											num = (this._FDD0 = 1);
											num4 = 15;
											continue;
										}
										goto IL_03a9;
									case 15:
										_FDD7 = awaiter;
										num4 = 16;
										continue;
									case 16:
										_FDD1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										num4 = 17;
										continue;
									case 17:
										return;
									case 18:
										_FDD7 = default(TaskAwaiter<string>);
										num4 = 19;
										continue;
									case 19:
										num = (this._FDD0 = -1);
										goto IL_03a9;
									case 20:
										if (_FDD5.IsSuccessStatusCode)
										{
											obj._FDE5.Stop();
											num4 = 21;
										}
										else
										{
											obj._FDE5.Stop();
											num4 = 23;
										}
										continue;
									case 21:
										obj._FDD1(result);
										num4 = 22;
										continue;
									case 23:
										((Control)obj.m__FDE0).Text = $"Ошибка: {_FDD5.StatusCode}";
										num4 = 24;
										continue;
									case 24:
										MessageBox.Show($"Ошибка при получении списка друзей: {_FDD5.StatusCode}", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
										break;
									case 22:
										break;
										IL_03a9:
										result = awaiter.GetResult();
										num4 = 20;
										continue;
										IL_02ff:
										result2 = awaiter2.GetResult();
										num4 = 12;
										continue;
									}
									_FDD5 = null;
									num4 = 25;
									continue;
									end_IL_016d:
									break;
								}
							}
							finally
							{
								if (num < 0 && _FDD4 != null)
								{
									((IDisposable)_FDD4).Dispose();
								}
							}
							_FDD4 = null;
						}
						finally
						{
							if (num < 0 && _FDD3 != null)
							{
								((IDisposable)_FDD3).Dispose();
							}
						}
						_FDD3 = null;
					}
					catch (Exception ex)
					{
						int num5 = 0;
						while (true)
						{
							switch (num5)
							{
							case 0:
								obj._FDE5.Stop();
								num5 = 1;
								continue;
							case 1:
								((Control)obj.m__FDE0).Text = "Ошибка загрузки";
								num5 = 2;
								continue;
							case 2:
								MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
								num5 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						if (num < 0)
						{
							((Control)obj._FDE2).Enabled = true;
						}
					}
					end_IL_0019:;
				}
				catch (Exception exception)
				{
					int num6 = 0;
					while (true)
					{
						switch (num6)
						{
						default:
							return;
						case 0:
							this._FDD0 = -2;
							num6 = 1;
							break;
						case 1:
							_FDD1.SetException(exception);
							num6 = 2;
							break;
						}
					}
				}
				this._FDD0 = -2;
			}
			_FDD1.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ﷐
			this._FDD0();
		}

		private void _FDD0(IAsyncStateMachine _FDD0)
		{
			_FDD1.SetStateMachine(_FDD0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _FDD0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ﷐
			this._FDD0(_FDD0);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _FDD5 : IAsyncStateMachine
	{
		public int _FDD0;

		public AsyncTaskMethodBuilder<bool> _FDD1;

		public _FDD7 _FDD2;

		private TaskAwaiter<bool> _FDD3;

		private void _FDD0()
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = this._FDD0;
			TaskAwaiter<bool> awaiter = default(TaskAwaiter<bool>);
			bool result = default(bool);
			for (int num2 = 0; num2 == 0; num2 = 1)
			{
				_FDD7 obj = _FDD2;
				try
				{
					int num3;
					if (num != 0)
					{
						if (!global::_FDD2._FDD0(obj.m__FDD7))
						{
							global::_FDD1 obj2 = new global::_FDD1(global::_FDD2._FDD0());
							try
							{
								((Form)obj2).ShowDialog();
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)obj2)?.Dispose();
								}
							}
							Application.Exit();
							num3 = 0;
						}
						else
						{
							awaiter = Task.Run((Func<bool>)obj._FDDD).GetAwaiter();
							num3 = 2;
						}
					}
					else
					{
						awaiter = _FDD3;
						num3 = 6;
					}
					while (true)
					{
						switch (num3)
						{
						case 0:
							result = false;
							num3 = 1;
							continue;
						case 1:
							break;
						case 2:
							if (!awaiter.IsCompleted)
							{
								num = (this._FDD0 = 0);
								num3 = 3;
								continue;
							}
							goto IL_0114;
						case 3:
							_FDD3 = awaiter;
							num3 = 4;
							continue;
						case 4:
							_FDD1.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							num3 = 5;
							continue;
						case 5:
							return;
						case 6:
							_FDD3 = default(TaskAwaiter<bool>);
							num3 = 7;
							continue;
						case 7:
							num = (this._FDD0 = -1);
							goto IL_0114;
						case 8:
							if (obj.m__FDD7._FDD0)
							{
								obj.m__FDD8._FDD0();
							}
							result = true;
							num3 = 9;
							continue;
						case 9:
							break;
						case 10:
							{
								result = false;
								num3 = 11;
								continue;
							}
							IL_0114:
							if (awaiter.GetResult())
							{
								obj.m__FDDA._FDD2();
								num3 = 8;
							}
							else
							{
								MessageBox.Show("Не удалось установить сертификат. Приложение будет закрыто.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
								num3 = 10;
							}
							continue;
						}
						break;
					}
				}
				catch (Exception exception)
				{
					int num4 = 0;
					while (true)
					{
						switch (num4)
						{
						default:
							return;
						case 0:
							this._FDD0 = -2;
							num4 = 1;
							break;
						case 1:
							_FDD1.SetException(exception);
							num4 = 2;
							break;
						}
					}
				}
				this._FDD0 = -2;
			}
			_FDD1.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ﷐
			this._FDD0();
		}

		private void _FDD0(IAsyncStateMachine _FDD0)
		{
			_FDD1.SetStateMachine(_FDD0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _FDD0)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ﷐
			this._FDD0(_FDD0);
		}
	}

	private Button m__FDD0;

	private Button m__FDD1;

	private Button m__FDD2;

	private Button m__FDD3;

	private Label m__FDD4;

	private Panel m__FDD5;

	private Timer m__FDD6;

	private _FDDF m__FDD7;

	private _FDD6 m__FDD8;

	private _FDDB m__FDD9;

	private global::_FDD5 m__FDDA;

	private _FDD9 m__FDDB;

	private Panel m__FDDC;

	private PictureBox m__FDDD;

	private Panel m__FDDE;

	private ListView m__FDDF;

	private Label m__FDE0;

	private TextBox _FDE1;

	private Button _FDE2;

	private CheckBox _FDE3;

	private bool _FDE4;

	private Timer _FDE5;

	private int _FDE6;

	private string _FDE7;

	private IContainer _FDE8;

	[DllImport("user32.dll")]
	private static extern IntPtr GetWindowDC(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	public _FDD7()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected O, but got Unknown
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected O, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Expected O, but got Unknown
		if (true)
		{
		}
		_FDE7 = "";
		((Form)this)._002Ector();
		_FDD1 obj = new _FDD1
		{
			_FDD3 = this
		};
		_FDDB();
		((Control)this).Text = "Mimicry Unlocker by ED//ARD";
		((Control)this).DoubleBuffered = true;
		this.m__FDD7 = new _FDDF();
		this.m__FDD7._FDD9();
		this.m__FDD8 = new _FDD6(this.m__FDD7);
		this.m__FDD9 = new _FDDB(this.m__FDD8);
		this.m__FDDA = new global::_FDD5(this.m__FDD7);
		this.m__FDDA._FDD0 += _FDD0;
		this.m__FDDB = new _FDD9(this.m__FDD7);
		_FDD0();
		_FDD1();
		_FDD4();
		_FDDA();
		_FDD5();
		this.m__FDDB._FDD6();
		((Form)this).Shown += _FDD4;
		((Control)this).Paint += new PaintEventHandler(_FDD0);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).BackColor = Color.FromArgb(15, 5, 30);
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Location = new Point((Screen.PrimaryScreen.WorkingArea.Width - ((Control)this).Width) / 2, (Screen.PrimaryScreen.WorkingArea.Height - ((Control)this).Height) / 2);
		obj._FDD2 = new Panel
		{
			Size = new Size(70, 24),
			Location = new Point(((Control)this).Width - 64, 0),
			BackColor = Color.FromArgb(60, 0, 100)
		};
		obj._FDD0 = new Button
		{
			Size = new Size(34, 24),
			Location = new Point(0, 0),
			Text = "—",
			FlatStyle = (FlatStyle)0,
			BackColor = Color.FromArgb(60, 0, 100),
			ForeColor = Color.FromArgb(200, 150, 255),
			Font = new Font("Arial", 12f, (FontStyle)1),
			Cursor = Cursors.Hand,
			TextAlign = (ContentAlignment)32
		};
		((ButtonBase)obj._FDD0).FlatAppearance.BorderSize = 0;
		((Control)obj._FDD0).Click += _FDDB;
		obj._FDD1 = new Button
		{
			Size = new Size(34, 24),
			Location = new Point(36, 0),
			Text = "×",
			FlatStyle = (FlatStyle)0,
			BackColor = Color.FromArgb(60, 0, 100),
			ForeColor = Color.FromArgb(200, 150, 255),
			Font = new Font("Arial", 14f, (FontStyle)1),
			Cursor = Cursors.Hand,
			TextAlign = (ContentAlignment)32
		};
		((ButtonBase)obj._FDD1).FlatAppearance.BorderSize = 0;
		((Control)obj._FDD1).Click += _FDDC;
		((Control)obj._FDD0).MouseEnter += obj._FDD0;
		((Control)obj._FDD0).MouseLeave += obj._FDD1;
		((Control)obj._FDD1).MouseEnter += obj._FDD2;
		((Control)obj._FDD1).MouseLeave += obj._FDD3;
		((Control)obj._FDD2).Controls.Add((Control)(object)obj._FDD0);
		((Control)obj._FDD2).Controls.Add((Control)(object)obj._FDD1);
		((Control)this).Controls.Add((Control)(object)obj._FDD2);
		((Control)this.m__FDD5).MouseDown += new MouseEventHandler(_FDD0);
		((Form)this).ResizeEnd += obj._FDD4;
		((Control)this).SizeChanged += obj._FDD5;
		((Control)obj._FDD2).BringToFront();
		((Control)this.m__FDD4).MouseDown += new MouseEventHandler(_FDD1);
		_FDE5 = new Timer();
		_FDE5.Tick += _FDD0;
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		_FDE6 = (_FDE6 + 1) % 4;
		for (int num = 0; num == 0; num = 1)
		{
			((Control)this.m__FDE0).Text = _FDE7 + new string('.', _FDE6);
		}
	}

	private void _FDD0(string _FDD0)
	{
		int num;
		if (((Control)this).InvokeRequired)
		{
			((Control)this).Invoke((Delegate)new Action<string>(this._FDD0), new object[1] { _FDD0 });
			num = 0;
		}
		else
		{
			_FDD3();
			num = 1;
		}
		if (num == 0)
		{
		}
	}

	private void _FDD0(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, Color.FromArgb(15, 5, 30), Color.FromArgb(40, 20, 60), 90f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void WndProc(ref Message m)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		IntPtr windowDC = default(IntPtr);
		int num;
		if (((Message)(ref m)).Msg == 133)
		{
			windowDC = GetWindowDC(((Control)this).Handle);
			num = 0;
		}
		else if (((Message)(ref m)).Msg == 134)
		{
			((Message)(ref m)).Result = new IntPtr(1);
			num = 3;
		}
		else
		{
			((Form)this).WndProc(ref m);
			num = 4;
		}
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
			{
				Graphics val = Graphics.FromHdc(windowDC);
				try
				{
					Rectangle rectangle = new Rectangle(0, 0, ((Control)this).Width, ((Control)this).Height);
					LinearGradientBrush val2 = new LinearGradientBrush(rectangle, Color.FromArgb(60, 0, 100), Color.FromArgb(0, 80, 120), 45f);
					try
					{
						val.FillRectangle((Brush)(object)val2, rectangle);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				ReleaseDC(((Control)this).Handle, windowDC);
				num = 1;
				break;
			}
			case 1:
				((Message)(ref m)).Result = IntPtr.Zero;
				num = 2;
				break;
			case 2:
				return;
			case 3:
				return;
			}
		}
	}

	private void _FDD0()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected O, but got Unknown
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Expected O, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Expected O, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected O, but got Unknown
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected O, but got Unknown
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected O, but got Unknown
		int width = 380;
		int num = 0;
		int num2 = default(int);
		int num4 = default(int);
		int x = default(int);
		int num5 = default(int);
		Size clientSize = default(Size);
		int num3 = default(int);
		Label val = default(Label);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				num2 = 60;
				num = 1;
				break;
			case 1:
				num4 = 15;
				num = 2;
				break;
			case 2:
				x = 35;
				num = 3;
				break;
			case 3:
				((Form)this).Size = new Size(1000, 500);
				num = 4;
				break;
			case 4:
				this.m__FDD5 = new Panel
				{
					Size = new Size(1000, 60),
					Dock = (DockStyle)1
				};
				num = 5;
				break;
			case 5:
				((Control)this.m__FDD5).Paint += new PaintEventHandler(_FDD2);
				num = 6;
				break;
			case 6:
				this.m__FDD4 = new Label
				{
					Text = "Mimicry Unlocker by ED//ARD",
					Font = new Font("Calibri Light", 22f, (FontStyle)1),
					ForeColor = Color.FromArgb(200, 100, 255),
					AutoSize = false,
					Size = new Size(1000, 60),
					TextAlign = (ContentAlignment)32
				};
				num = 7;
				break;
			case 7:
				((Control)this.m__FDD5).Controls.Add((Control)(object)this.m__FDD4);
				num = 8;
				break;
			case 8:
				((Control)this).Controls.Add((Control)(object)this.m__FDD5);
				num = 9;
				break;
			case 9:
				num5 = num2 * 4 + num4 * 3;
				num = 10;
				break;
			case 10:
				clientSize = ((Form)this).ClientSize;
				num = 11;
				break;
			case 11:
				num3 = (clientSize.Height - num5) / 2;
				num = 12;
				break;
			case 12:
				this.m__FDD0 = new Button
				{
					Size = new Size(width, num2),
					Location = new Point(x, num3),
					Text = "ЗАПУСТИТЬ ИГРУ",
					BackColor = Color.FromArgb(100, 0, 200),
					FlatStyle = (FlatStyle)0,
					Font = new Font("Arial", 14f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 230, 0)
				};
				num = 13;
				break;
			case 13:
				((ButtonBase)this.m__FDD0).FlatAppearance.BorderSize = 0;
				num = 14;
				break;
			case 14:
				((Control)this.m__FDD0).Click += _FDD8;
				num = 15;
				break;
			case 15:
				this.m__FDD1 = new Button
				{
					Size = new Size(width, num2),
					Location = new Point(x, num3 + num2 + num4),
					Text = "НАСТРОЙКИ",
					BackColor = Color.FromArgb(100, 0, 200),
					FlatStyle = (FlatStyle)0,
					Font = new Font("Arial", 14f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 230, 0)
				};
				num = 16;
				break;
			case 16:
				((ButtonBase)this.m__FDD1).FlatAppearance.BorderSize = 0;
				num = 17;
				break;
			case 17:
				((Control)this.m__FDD1).Click += _FDD6;
				num = 18;
				break;
			case 18:
				this.m__FDD2 = new Button
				{
					Size = new Size(width, num2),
					Location = new Point(x, num3 + (num2 + num4) * 2),
					Text = "MAGIC BUTTON ✨",
					BackColor = Color.FromArgb(100, 0, 200),
					FlatStyle = (FlatStyle)0,
					Font = new Font("Arial", 14f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 230, 0)
				};
				num = 19;
				break;
			case 19:
				((ButtonBase)this.m__FDD2).FlatAppearance.BorderSize = 0;
				num = 20;
				break;
			case 20:
				((Control)this.m__FDD2).Click += _FDD9;
				num = 21;
				break;
			case 21:
				this.m__FDD3 = new Button
				{
					Size = new Size(width, num2),
					Location = new Point(x, num3 + (num2 + num4) * 3),
					Text = "ЧТО НОВОГО?",
					BackColor = Color.FromArgb(100, 0, 200),
					FlatStyle = (FlatStyle)0,
					Font = new Font("Arial", 14f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 230, 0)
				};
				num = 22;
				break;
			case 22:
				((ButtonBase)this.m__FDD3).FlatAppearance.BorderSize = 0;
				num = 23;
				break;
			case 23:
				((Control)this.m__FDD3).Click += _FDD7;
				num = 24;
				break;
			case 24:
				((Control)this).Controls.AddRange((Control[])(object)new Control[4]
				{
					(Control)this.m__FDD0,
					(Control)this.m__FDD1,
					(Control)this.m__FDD2,
					(Control)this.m__FDD3
				});
				num = 25;
				break;
			case 25:
			{
				Label val2 = new Label
				{
					Text = "v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2),
					Font = new Font("Calibri Light", 9f, (FontStyle)0),
					ForeColor = Color.FromArgb(150, 100, 255),
					AutoSize = true
				};
				clientSize = ((Form)this).ClientSize;
				((Control)val2).Location = new Point(10, clientSize.Height - 25);
				val = val2;
				num = 26;
				break;
			}
			case 26:
				((Control)this).Controls.Add((Control)(object)val);
				num = 27;
				break;
			}
		}
	}

	private void _FDD1()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected O, but got Unknown
		//IL_0470: Expected O, but got Unknown
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected O, but got Unknown
		int num = 500;
		int num2 = 0;
		int num3 = default(int);
		int num4 = default(int);
		int num5 = default(int);
		int num6 = default(int);
		int width = default(int);
		Panel val = default(Panel);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				num3 = 350;
				num2 = 1;
				break;
			case 1:
				num4 = 10;
				num2 = 2;
				break;
			case 2:
				num5 = 10;
				num2 = 3;
				break;
			case 3:
				this.m__FDDE = new Panel
				{
					Size = new Size(num, num3),
					Location = new Point(((Form)this).ClientSize.Width - num - num4, 75)
				};
				num2 = 4;
				break;
			case 4:
				((Control)this.m__FDDE).Paint += new PaintEventHandler(_FDD3);
				num2 = 5;
				break;
			case 5:
				this.m__FDE0 = new Label
				{
					Text = "Список друзей",
					Font = new Font("Calibri Light", 14f, (FontStyle)1),
					ForeColor = Color.FromArgb(200, 100, 255),
					AutoSize = false,
					Size = new Size(num - 2, 30),
					TextAlign = (ContentAlignment)32,
					Location = new Point(0, 0)
				};
				num2 = 6;
				break;
			case 6:
				num6 = 110;
				num2 = 7;
				break;
			case 7:
				width = num - num6 - num5 * 3;
				num2 = 8;
				break;
			case 8:
				_FDE1 = new TextBox
				{
					Size = new Size(width, 28),
					Location = new Point(num5, 41),
					Font = new Font("Arial", 12f),
					BackColor = Color.FromArgb(40, 30, 70),
					ForeColor = Color.FromArgb(200, 150, 255),
					BorderStyle = (BorderStyle)1,
					AutoCompleteMode = (AutoCompleteMode)3,
					AutoCompleteSource = (AutoCompleteSource)64
				};
				num2 = 9;
				break;
			case 9:
				((Control)_FDE1).KeyUp += new KeyEventHandler(_FDD0);
				num2 = 10;
				break;
			case 10:
				((Control)_FDE1).Text = "Введите ник для поиска";
				num2 = 11;
				break;
			case 11:
				((Control)_FDE1).ForeColor = Color.FromArgb(100, 80, 150);
				num2 = 12;
				break;
			case 12:
				((Control)_FDE1).GotFocus += _FDDD;
				num2 = 13;
				break;
			case 13:
				((Control)_FDE1).LostFocus += _FDDE;
				num2 = 14;
				break;
			case 14:
				_FDE2 = new Button
				{
					Size = new Size(num6, 28),
					Location = new Point(((Control)_FDE1).Right + num5, 41),
					Text = "Обновить",
					BackColor = Color.FromArgb(100, 0, 200),
					FlatStyle = (FlatStyle)0,
					Font = new Font("Arial", 12f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 230, 0)
				};
				num2 = 15;
				break;
			case 15:
				((ButtonBase)_FDE2).FlatAppearance.BorderSize = 0;
				num2 = 16;
				break;
			case 16:
				((Control)_FDE2).Click += _FDD2;
				num2 = 17;
				break;
			case 17:
				_FDE3 = new CheckBox
				{
					Text = "Показывать друзей только со Steam",
					Font = new Font("Arial", 11f),
					ForeColor = Color.FromArgb(150, 100, 255),
					AutoSize = true,
					Location = new Point(num5, 75)
				};
				num2 = 18;
				break;
			case 18:
				_FDE3.CheckedChanged += _FDD1;
				num2 = 19;
				break;
			case 19:
				this.m__FDDF = new ListView
				{
					Size = new Size(num - 2, num3 - 105),
					Location = new Point(0, 105),
					BackColor = Color.FromArgb(40, 30, 70),
					ForeColor = Color.FromArgb(200, 150, 255),
					BorderStyle = (BorderStyle)0,
					View = (View)1,
					FullRowSelect = true,
					Font = new Font("Calibri", 10f)
				};
				num2 = 20;
				break;
			case 20:
				((Control)this.m__FDDF).DoubleClick += _FDDA;
				num2 = 21;
				break;
			case 21:
				this.m__FDDF.Columns.Add("Никнейм", 150);
				num2 = 22;
				break;
			case 22:
				this.m__FDDF.Columns.Add("PlayFabID", 150);
				num2 = 23;
				break;
			case 23:
				this.m__FDDF.Columns.Add("Steam", 170);
				num2 = 24;
				break;
			case 24:
				val = new Panel
				{
					Size = new Size(1, num3),
					Location = new Point(((Form)this).ClientSize.Width - num - num4 - 10, 75),
					BackColor = Color.FromArgb(100, 0, 200)
				};
				num2 = 25;
				break;
			case 25:
				((Control)this.m__FDDE).Controls.Add((Control)(object)this.m__FDE0);
				num2 = 26;
				break;
			case 26:
				((Control)this.m__FDDE).Controls.Add((Control)(object)_FDE1);
				num2 = 27;
				break;
			case 27:
				((Control)this.m__FDDE).Controls.Add((Control)(object)_FDE2);
				num2 = 28;
				break;
			case 28:
				((Control)this.m__FDDE).Controls.Add((Control)(object)_FDE3);
				num2 = 29;
				break;
			case 29:
				((Control)this.m__FDDE).Controls.Add((Control)(object)this.m__FDDF);
				num2 = 30;
				break;
			case 30:
				((Control)this).Controls.Add((Control)(object)this.m__FDDE);
				num2 = 31;
				break;
			case 31:
				((Control)this).Controls.Add((Control)(object)val);
				num2 = 32;
				break;
			}
		}
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		_FDE4 = _FDE3.Checked;
		for (int num = 0; num == 0; num = 1)
		{
			_FDD2();
		}
	}

	private void _FDD2(object _FDD0, EventArgs _FDD1)
	{
		_FDD3();
	}

	private void _FDD0(object _FDD0, KeyEventArgs _FDD1)
	{
		if (true)
		{
		}
		if (!(((Control)_FDE1).Text == "Введите ник для поиска"))
		{
			_FDD2();
		}
	}

	private void _FDD2()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		string text = ((Control)_FDE1).Text.Trim().ToLower();
		int num = 0;
		bool flag = default(bool);
		AutoCompleteStringCollection val = default(AutoCompleteStringCollection);
		List<ListViewItem> list = default(List<ListViewItem>);
		int num2 = default(int);
		string text4 = default(string);
		string text3 = default(string);
		string text2 = default(string);
		bool flag2 = default(bool);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				flag = !string.IsNullOrEmpty(text) && text != "введите ник для поиска";
				num = 1;
				break;
			case 1:
				val = new AutoCompleteStringCollection();
				num = 2;
				break;
			case 2:
				this.m__FDDF.BeginUpdate();
				num = 3;
				break;
			case 3:
				list = new List<ListViewItem>();
				num = 4;
				break;
			case 4:
				foreach (ListViewItem item2 in this.m__FDDF.Items)
				{
					ListViewItem item = item2;
					list.Add(item);
				}
				this.m__FDDF.Items.Clear();
				num = 5;
				break;
			case 5:
				num2 = 0;
				num = 6;
				break;
			case 6:
				foreach (ListViewItem item3 in list)
				{
					int num3 = 0;
					while (true)
					{
						switch (num3)
						{
						case 0:
							text4 = item3.Text.ToLower();
							num3 = 1;
							continue;
						case 1:
							text3 = item3.SubItems[1].Text.ToLower();
							num3 = 2;
							continue;
						case 2:
							text2 = item3.SubItems[2].Text.ToLower();
							num3 = 3;
							continue;
						case 3:
							flag2 = !string.IsNullOrEmpty(text2);
							num3 = 4;
							continue;
						case 4:
						{
							bool num4 = !flag || text4.Contains(text) || text3.Contains(text) || text2.Contains(text);
							bool flag3 = !_FDE4 || flag2;
							if (num4 && flag3)
							{
								item3.BackColor = (flag ? Color.FromArgb(60, 40, 100) : Color.FromArgb(40, 30, 70));
								num3 = 5;
								continue;
							}
							break;
						}
						case 5:
							this.m__FDDF.Items.Add(item3);
							num3 = 6;
							continue;
						case 6:
							num2++;
							num3 = 7;
							continue;
						case 7:
							if (flag)
							{
								val.Add(text4);
								num3 = 8;
								continue;
							}
							break;
						case 8:
							val.Add(text3);
							num3 = 9;
							continue;
						default:
							if (flag2)
							{
								val.Add(text2);
							}
							break;
						}
						break;
					}
				}
				this.m__FDDF.EndUpdate();
				num = 7;
				break;
			case 7:
				if (flag)
				{
					_FDE1.AutoCompleteCustomSource = val;
				}
				((Control)this.m__FDE0).Text = $"Список друзей ({num2}/{list.Count})";
				num = 8;
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_FDD4))]
	private void _FDD3()
	{
		_FDD4 stateMachine = default(_FDD4);
		stateMachine._FDD1 = AsyncVoidMethodBuilder.Create();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				stateMachine._FDD2 = this;
				num = 1;
				break;
			case 1:
				stateMachine._FDD0 = -1;
				num = 2;
				break;
			case 2:
				stateMachine._FDD1.Start(ref stateMachine);
				num = 3;
				break;
			}
		}
	}

	private void _FDD1(string _FDD0)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		this.m__FDDF.Items.Clear();
		int num = 0;
		int num5 = default(int);
		int num6 = default(int);
		string text = default(string);
		string text4 = default(string);
		string text5 = default(string);
		ListViewItem val = default(ListViewItem);
		int num3 = default(int);
		int num4 = default(int);
		string text6 = default(string);
		string text3 = default(string);
		string text2 = default(string);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				if (_FDD0.Contains("\"Friends\":") && _FDD0.Contains("]}"))
				{
					num5 = _FDD0.IndexOf("\"Friends\":") + 10;
					num = 1;
				}
				else
				{
					((Control)this.m__FDE0).Text = "Список друзей (0)";
					num = 6;
				}
				break;
			case 1:
				num6 = _FDD0.LastIndexOf("]}", StringComparison.Ordinal);
				num = 2;
				break;
			case 2:
				if (num5 > 10 && num6 > num5)
				{
					text = _FDD0.Substring(num5, num6 - num5 + 1);
					num = 3;
				}
				else
				{
					((Control)this.m__FDE0).Text = "Список друзей (0)";
					num = 5;
				}
				break;
			case 3:
				foreach (string item in _FDD2(text))
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 0:
							text4 = this._FDD0(item, "TitleDisplayName");
							num2 = 1;
							continue;
						case 1:
							if (string.IsNullOrEmpty(text4))
							{
								text4 = this._FDD0(item, "Username");
							}
							text5 = this._FDD0(item, "FriendPlayFabId");
							num2 = 2;
							continue;
						case 2:
							if (string.IsNullOrEmpty(text4))
							{
								text4 = "Неизвестно";
							}
							if (string.IsNullOrEmpty(text5))
							{
								text5 = "Неизвестно";
							}
							val = new ListViewItem(text4);
							num2 = 3;
							continue;
						case 3:
							val.SubItems.Add(text5);
							num2 = 4;
							continue;
						case 4:
							if (item.Contains("\"SteamInfo\":{"))
							{
								num3 = item.IndexOf("\"SteamInfo\":{") + 13;
								num2 = 5;
								continue;
							}
							val.SubItems.Add("");
							break;
						case 5:
							num4 = item.IndexOf("}", num3);
							num2 = 6;
							continue;
						case 6:
							if (num3 > 13 && num4 > num3)
							{
								text6 = item.Substring(num3, num4 - num3);
								num2 = 7;
							}
							else
							{
								val.SubItems.Add("");
								num2 = 13;
							}
							continue;
						case 7:
							text3 = this._FDD0(text6, "SteamId");
							num2 = 8;
							continue;
						case 8:
							if (!string.IsNullOrEmpty(text3))
							{
								text2 = "https://steamcommunity.com/profiles/" + text3;
								num2 = 9;
							}
							else
							{
								val.SubItems.Add("");
								num2 = 12;
							}
							continue;
						case 9:
							val.SubItems.Add(text2);
							num2 = 10;
							continue;
						case 10:
							val.Tag = text2;
							num2 = 11;
							continue;
						}
						break;
					}
					this.m__FDDF.Items.Add(val);
				}
				_FDD2();
				num = 4;
				break;
			case 4:
				return;
			case 5:
				return;
			}
		}
	}

	private List<string> _FDD2(string _FDD0)
	{
		List<string> list = new List<string>();
		int num = 0;
		int num2 = default(int);
		int num3 = default(int);
		bool flag = default(bool);
		int num4 = default(int);
		char c = default(char);
		string item = default(string);
		while (true)
		{
			switch (num)
			{
			case 0:
				num2 = 0;
				num = 1;
				continue;
			case 1:
				num3 = -1;
				num = 2;
				continue;
			case 2:
				flag = false;
				num = 3;
				continue;
			case 3:
				_FDD0 = _FDD0.Trim();
				num = 4;
				continue;
			case 4:
				if (!_FDD0.StartsWith("[") || !_FDD0.EndsWith("]"))
				{
					if (!_FDD0.StartsWith("["))
					{
						_FDD0 = "[" + _FDD0;
					}
					if (!_FDD0.EndsWith("]"))
					{
						_FDD0 += "]";
					}
				}
				num4 = 0;
				num = 5;
				continue;
			case 6:
				switch (c)
				{
				case '{':
					num2++;
					num = 7;
					continue;
				case '}':
					num2--;
					num = 10;
					continue;
				}
				goto case 9;
			case 7:
				if (num2 == 1)
				{
					num3 = num4;
					num = 8;
					continue;
				}
				goto case 9;
			case 8:
				flag = true;
				num = 9;
				continue;
			case 10:
				if (num2 == 0 && flag)
				{
					if (num3 >= 0 && num4 > num3)
					{
						item = _FDD0.Substring(num3, num4 - num3 + 1);
						num = 11;
						continue;
					}
					goto IL_012e;
				}
				goto case 9;
			default:
				list.Add(item);
				goto IL_012e;
			case 9:
				num4++;
				break;
			case 5:
				break;
				IL_012e:
				flag = false;
				goto case 9;
			}
			if (num4 >= _FDD0.Length)
			{
				break;
			}
			c = _FDD0[num4];
			num = 6;
		}
		return list;
	}

	private string _FDD0(string _FDD0, string _FDD1)
	{
		string text = "\"" + _FDD1 + "\":";
		int num = 0;
		int i = default(int);
		int num2 = default(int);
		int num3 = default(int);
		bool flag = default(bool);
		while (true)
		{
			switch (num)
			{
			case 0:
				i = _FDD0.IndexOf(text);
				num = 1;
				continue;
			case 1:
				if (i >= 0)
				{
					i += text.Length;
					num = 2;
					continue;
				}
				break;
			case 2:
				for (; i < _FDD0.Length && char.IsWhiteSpace(_FDD0[i]); i++)
				{
				}
				if (i < _FDD0.Length)
				{
					if (_FDD0[i] == '"')
					{
						i++;
						num = 3;
						continue;
					}
					num2 = _FDD0.IndexOfAny(new char[2] { ',', '}' }, i);
					num = 8;
					continue;
				}
				break;
			case 3:
				num3 = i;
				num = 4;
				continue;
			case 4:
				flag = false;
				num = 5;
				continue;
			case 6:
				num3++;
				num = 7;
				continue;
			case 5:
			case 7:
				while (num3 < _FDD0.Length)
				{
					if (_FDD0[num3] != '\\')
					{
						if (_FDD0[num3] == '"' && !flag)
						{
							break;
						}
						if (flag)
						{
							flag = false;
						}
						num3++;
						continue;
					}
					goto IL_00b8;
				}
				if (num3 > i && num3 < _FDD0.Length)
				{
					return _FDD0.Substring(i, num3 - i);
				}
				break;
			default:
				{
					if (num2 > i)
					{
						return _FDD0.Substring(i, num2 - i).Trim();
					}
					break;
				}
				IL_00b8:
				flag = !flag;
				num = 6;
				continue;
			}
			break;
		}
		return string.Empty;
	}

	private void _FDD4()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		this.m__FDDC = new Panel
		{
			Size = ((Form)this).ClientSize,
			Location = new Point(0, 0),
			BackColor = Color.FromArgb(15, 5, 30)
		};
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDDD = new PictureBox
				{
					Size = new Size(100, 100),
					Location = new Point((((Form)this).ClientSize.Width - 100) / 2, (((Form)this).ClientSize.Height - 100) / 2),
					Image = (Image)(object)global::_FDE3._FDD2(),
					SizeMode = (PictureBoxSizeMode)4
				};
				num = 1;
				break;
			case 1:
				ImageAnimator.Animate(this.m__FDDD.Image, (EventHandler)_FDD3);
				num = 2;
				break;
			case 2:
				((Control)this.m__FDDD).Paint += new PaintEventHandler(_FDD1);
				num = 3;
				break;
			case 3:
				((Control)this.m__FDDC).Controls.Add((Control)(object)this.m__FDDD);
				num = 4;
				break;
			case 4:
				((Control)this.m__FDDC).Visible = false;
				num = 5;
				break;
			case 5:
				((Control)this).Controls.Add((Control)(object)this.m__FDDC);
				num = 6;
				break;
			case 6:
				((Control)this.m__FDDC).BringToFront();
				num = 7;
				break;
			}
		}
	}

	private void _FDD3(object _FDD0, EventArgs _FDD1)
	{
		_FDD2 obj = new _FDD2();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 0:
				obj._FDD0 = this;
				num = 1;
				continue;
			case 1:
				obj._FDD1 = _FDD0;
				num = 2;
				continue;
			case 2:
				obj._FDD2 = _FDD1;
				num = 3;
				continue;
			}
			if (((Control)this).IsDisposed || ((Control)this).Disposing)
			{
				return;
			}
			if (((Control)this).InvokeRequired)
			{
				try
				{
					((Control)this).Invoke((Delegate)new Action(obj._FDD0));
					return;
				}
				catch (ObjectDisposedException)
				{
					return;
				}
			}
			if (this.m__FDDD != null && !((Control)this.m__FDDD).IsDisposed)
			{
				((Control)this.m__FDDD).Invalidate();
			}
			return;
		}
	}

	private void _FDD1(object _FDD0, PaintEventArgs _FDD1)
	{
		ImageAnimator.UpdateFrames(this.m__FDDD.Image);
		for (int num = 0; num == 0; num = 1)
		{
			_FDD1.Graphics.DrawImage(this.m__FDDD.Image, new Point(0, 0));
		}
	}

	private void _FDD5()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		this.m__FDD6 = new Timer();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDD6.Interval = 500;
				num = 1;
				break;
			case 1:
				this.m__FDD6.Tick += _FDD5;
				num = 2;
				break;
			case 2:
				this.m__FDD6.Start();
				num = 3;
				break;
			}
		}
	}

	private void _FDD4(object _FDD0, EventArgs _FDD1)
	{
		_FDD6();
		for (int num = 0; num == 0; num = 1)
		{
			Task.Run((Func<Task?>)_FDDC);
		}
	}

	private void _FDD6()
	{
		((Control)this.m__FDDC).Visible = true;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this.m__FDDC).BringToFront();
				num = 1;
				break;
			case 1:
				Application.DoEvents();
				num = 2;
				break;
			}
		}
	}

	private void _FDD7()
	{
		((Control)this.m__FDDC).Visible = false;
	}

	[AsyncStateMachine(typeof(_FDD5))]
	private Task<bool> _FDD8()
	{
		_FDD5 stateMachine = default(_FDD5);
		stateMachine._FDD1 = AsyncTaskMethodBuilder<bool>.Create();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 0:
				stateMachine._FDD2 = this;
				num = 1;
				break;
			case 1:
				stateMachine._FDD0 = -1;
				num = 2;
				break;
			case 2:
				stateMachine._FDD1.Start(ref stateMachine);
				num = 3;
				break;
			default:
				return stateMachine._FDD1.Task;
			}
		}
	}

	private void _FDD5(object _FDD0, EventArgs _FDD1)
	{
		_FDD9();
	}

	private void _FDD9()
	{
		bool flag = this.m__FDD8._FDD1();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this.m__FDD0).Enabled = !flag;
				num = 1;
				break;
			case 1:
				((Control)this.m__FDD0).BackColor = (flag ? Color.FromArgb(50, 0, 100) : Color.FromArgb(100, 0, 200));
				num = 2;
				break;
			case 2:
				((Control)this.m__FDD0).ForeColor = (flag ? Color.FromArgb(150, 150, 150) : Color.FromArgb(255, 230, 0));
				num = 3;
				break;
			}
		}
	}

	private void _FDD6(object _FDD0, EventArgs _FDD1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		_FDDD obj = new _FDDD(this.m__FDD7);
		try
		{
			if ((int)((Form)obj).ShowDialog() == 1)
			{
				this.m__FDD7._FDDA();
				this.m__FDD8._FDD3();
			}
		}
		finally
		{
			((IDisposable)obj)?.Dispose();
		}
	}

	private void _FDD7(object _FDD0, EventArgs _FDD1)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (true)
		{
		}
		_FDE0 obj = new _FDE0();
		try
		{
			((Form)obj).ShowDialog();
		}
		finally
		{
			((IDisposable)obj)?.Dispose();
		}
	}

	private void _FDD8(object _FDD0, EventArgs _FDD1)
	{
		this.m__FDD8._FDD0();
	}

	private void _FDD9(object _FDD0, EventArgs _FDD1)
	{
		this.m__FDD9._FDD0();
	}

	private void _FDDA(object _FDD0, EventArgs _FDD1)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (this.m__FDDF.SelectedItems.Count <= 0)
		{
			return;
		}
		ListViewItem val = this.m__FDDF.SelectedItems[0];
		if (val.Tag == null || string.IsNullOrEmpty(val.Tag.ToString()))
		{
			return;
		}
		try
		{
			Process.Start(val.Tag.ToString());
		}
		catch (Exception ex)
		{
			for (int num = 0; num == 0; num = 1)
			{
				MessageBox.Show("Не удалось открыть профиль Steam: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
			}
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		((Form)this).OnFormClosing(e);
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDDA._FDD3();
				num = 1;
				break;
			case 1:
				if (this.m__FDD7._FDD1 && !this.m__FDDB._FDD0)
				{
					this.m__FDD8._FDD2();
				}
				this.m__FDD6.Stop();
				num = 2;
				break;
			case 2:
				_FDE5.Stop();
				num = 3;
				break;
			case 3:
				this.m__FDDB._FDD8();
				num = 4;
				break;
			}
		}
	}

	private void _FDDA()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(this.m__FDD7._FDD2) || !this.m__FDD8._FDD0(this.m__FDD7._FDD2))
		{
			FolderBrowserDialog val = new FolderBrowserDialog();
			try
			{
				val.Description = "Выберите папку с игрой, содержащую игру Мимикрия";
				int num = 0;
				string selectedPath = default(string);
				while (true)
				{
					switch (num)
					{
					default:
						return;
					case 0:
						if ((int)((CommonDialog)val).ShowDialog() == 1)
						{
							selectedPath = val.SelectedPath;
							num = 1;
						}
						else
						{
							MessageBox.Show("Необходимо выбрать папку с игрой. Приложение будет закрыто.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
							num = 7;
						}
						break;
					case 1:
						if (this.m__FDD8._FDD0(selectedPath))
						{
							this.m__FDD7._FDD2 = selectedPath;
							num = 2;
						}
						else
						{
							MessageBox.Show("Выбранная папка не содержит Mimicry.exe или Mimicry_Data. Пожалуйста, выберите правильную папку.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
							num = 5;
						}
						break;
					case 2:
						this.m__FDD7._FDDA();
						num = 3;
						break;
					case 3:
						this.m__FDD8._FDD3();
						num = 4;
						break;
					case 4:
						return;
					case 5:
						_FDDA();
						num = 6;
						break;
					case 6:
						return;
					case 7:
						Application.Exit();
						num = 8;
						break;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		this.m__FDD8._FDD3();
	}

	protected override void Dispose(bool disposing)
	{
		if (true)
		{
		}
		if (disposing && _FDE8 != null)
		{
			_FDE8.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void _FDDB()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(_FDD7));
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this).SuspendLayout();
				num = 1;
				break;
			case 1:
				((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
				num = 2;
				break;
			case 2:
				((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
				num = 3;
				break;
			case 3:
				((Form)this).ClientSize = new Size(450, 250);
				num = 4;
				break;
			case 4:
				((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
				num = 5;
				break;
			case 5:
				((Control)this).Name = "MainForm";
				num = 6;
				break;
			case 6:
				((Control)this).Text = "Mimicry Unlocker";
				num = 7;
				break;
			case 7:
				((Control)this).ResumeLayout(false);
				num = 8;
				break;
			}
		}
	}

	private void _FDDB(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).WindowState = (FormWindowState)1;
	}

	private void _FDDC(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}

	private void _FDD0(object _FDD0, MouseEventArgs _FDD1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		if ((int)_FDD1.Button == 1048576)
		{
			ReleaseCapture();
			SendMessage(((Control)this).Handle, 161, 2, 0);
		}
	}

	private void _FDD1(object _FDD0, MouseEventArgs _FDD1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		if ((int)_FDD1.Button == 1048576)
		{
			ReleaseCapture();
			SendMessage(((Control)this).Handle, 161, 2, 0);
		}
	}

	private void _FDD2(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this.m__FDD5).ClientRectangle, Color.FromArgb(60, 0, 100), Color.FromArgb(0, 80, 120), 45f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this.m__FDD5).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD3(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this.m__FDDE).ClientRectangle, Color.FromArgb(30, 20, 50), Color.FromArgb(50, 30, 80), 90f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this.m__FDDE).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDDD(object _FDD0, EventArgs _FDD1)
	{
		if (true)
		{
		}
		if (((Control)_FDE1).Text == "Введите ник для поиска")
		{
			((Control)_FDE1).Text = "";
			((Control)_FDE1).ForeColor = Color.FromArgb(200, 150, 255);
		}
	}

	private void _FDDE(object _FDD0, EventArgs _FDD1)
	{
		if (true)
		{
		}
		if (string.IsNullOrEmpty(((Control)_FDE1).Text))
		{
			((Control)_FDE1).Text = "Введите ник для поиска";
			((Control)_FDE1).ForeColor = Color.FromArgb(100, 80, 150);
		}
	}

	[AsyncStateMachine(typeof(_FDD0))]
	private Task _FDDC()
	{
		_FDD0 stateMachine = default(_FDD0);
		stateMachine._FDD1 = AsyncTaskMethodBuilder.Create();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 0:
				stateMachine._FDD2 = this;
				num = 1;
				break;
			case 1:
				stateMachine._FDD0 = -1;
				num = 2;
				break;
			case 2:
				stateMachine._FDD1.Start(ref stateMachine);
				num = 3;
				break;
			default:
				return stateMachine._FDD1.Task;
			}
		}
	}

	private void _FDDF(object _FDD0, EventArgs _FDD1)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (this.m__FDDF.SelectedItems.Count <= 0)
		{
			return;
		}
		string text = this.m__FDDF.SelectedItems[0].SubItems[1].Text;
		int num = 0;
		while (true)
		{
			if (num == 0)
			{
				if (!string.IsNullOrEmpty(text))
				{
					Clipboard.SetText(text);
					num = 1;
					continue;
				}
				break;
			}
			MessageBox.Show("PlayFabID скопирован в буфер обмена.", "Информация", (MessageBoxButtons)0, (MessageBoxIcon)64);
			break;
		}
	}

	private void _FDE0(object _FDD0, EventArgs _FDD1)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (this.m__FDDF.SelectedItems.Count <= 0)
		{
			return;
		}
		ListViewItem val = this.m__FDDF.SelectedItems[0];
		if (val.Tag != null && !string.IsNullOrEmpty(val.Tag.ToString()))
		{
			try
			{
				Process.Start(val.Tag.ToString());
				return;
			}
			catch (Exception ex)
			{
				for (int num = 0; num == 0; num = 1)
				{
					MessageBox.Show("Не удалось открыть профиль Steam: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
				}
				return;
			}
		}
		MessageBox.Show("У этого пользователя нет прикрепленного аккаунта Steam.", "Информация", (MessageBoxButtons)0, (MessageBoxIcon)64);
	}

	private bool _FDDD()
	{
		return this.m__FDDA._FDD1();
	}
}
public class _FDD8 : Form
{
	private delegate IntPtr _FDD0(int nCode, IntPtr wParam, IntPtr lParam);

	private struct _FDD1
	{
		public int _FDD0;

		public int _FDD1;

		public int _FDD2;

		public int _FDD3;
	}

	private struct _FDD2
	{
		public int _FDD0;

		public int _FDD1;
	}

	private string m__FDD0;

	private string m__FDD1;

	private string m__FDD2;

	private Timer m__FDD3;

	private int m__FDD4;

	private bool m__FDD5;

	private DateTime _FDD6;

	private bool _FDD7;

	private IntPtr m__FDD8;

	private _FDD0 _FDD9;

	private IContainer _FDDA;

	protected override CreateParams _FDD0
	{
		get
		{
			if (true)
			{
			}
			CreateParams createParams = ((Form)this).CreateParams;
			createParams.ExStyle |= 0x20;
			return createParams;
		}
	}

	[DllImport("user32.dll")]
	private static extern int GetWindowLong(IntPtr hwnd, int index);

	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out _FDD1 lpRect);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr hWnd, out _FDD1 lpRect);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr hWnd, ref _FDD2 lpPoint);

	[DllImport("user32.dll")]
	private static extern IntPtr SetWindowsHookEx(int idHook, _FDD0 lpfn, IntPtr hInstance, int threadId);

	[DllImport("user32.dll")]
	private static extern bool UnhookWindowsHookEx(IntPtr idHook);

	[DllImport("user32.dll")]
	private static extern IntPtr CallNextHookEx(IntPtr idHook, int nCode, IntPtr wParam, IntPtr lParam);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetModuleHandle(string lpModuleName);

	public _FDD8()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (true)
		{
		}
		this.m__FDD0 = "Edward Solutions";
		this.m__FDD1 = "Mimicry Unlocker";
		this.m__FDD2 = "Спавн оружия: Y";
		m__FDD8 = IntPtr.Zero;
		((Form)this)._002Ector();
		_FDD5();
		_FDD2();
		_FDD3();
		((Form)this).FormClosing += new FormClosingEventHandler(_FDD0);
		_FDD9 = _FDD0;
		m__FDD8 = SetWindowsHookEx(5, _FDD9, GetModuleHandle(null), 0);
	}

	private IntPtr _FDD0(int _FDD0, IntPtr _FDD1, IntPtr _FDD2)
	{
		if (true)
		{
		}
		if (_FDD0 == 4 && _FDD2 == ((Control)this).Handle && !_FDD7)
		{
			this._FDD0();
			return (IntPtr)1;
		}
		return CallNextHookEx(m__FDD8, _FDD0, _FDD1, _FDD2);
	}

	private void _FDD0(object _FDD0, FormClosingEventArgs _FDD1)
	{
		if (true)
		{
		}
		if (!_FDD7)
		{
			((CancelEventArgs)(object)_FDD1).Cancel = true;
			this._FDD0();
		}
	}

	private void _FDD0()
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("Mimicry");
			int num = 0;
			int i = default(int);
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 0:
					i = 0;
					num = 1;
					break;
				case 1:
					for (; i < processesByName.Length; i++)
					{
						Process process = processesByName[i];
						try
						{
							process.Kill();
						}
						catch (Exception)
						{
						}
					}
					_FDD7 = true;
					num = 2;
					break;
				case 2:
					Application.Exit();
					num = 3;
					break;
				}
			}
		}
		catch (Exception)
		{
			do
			{
				Process.GetCurrentProcess().Kill();
			}
			while (1 == 0);
		}
	}

	public void _FDD1()
	{
		_FDD7 = true;
		int num = 0;
		while (true)
		{
			if (num == 0)
			{
				if (m__FDD8 != IntPtr.Zero)
				{
					UnhookWindowsHookEx(m__FDD8);
					num = 1;
					continue;
				}
				break;
			}
			m__FDD8 = IntPtr.Zero;
			break;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((Form)this).OnLoad(e);
		int num = 0;
		int windowLong = default(int);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				windowLong = GetWindowLong(((Control)this).Handle, -20);
				num = 1;
				break;
			case 1:
				SetWindowLong(((Control)this).Handle, -20, windowLong | 0x20);
				num = 2;
				break;
			}
		}
	}

	private void _FDD2()
	{
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Form)this).StartPosition = (FormStartPosition)0;
				num = 1;
				break;
			case 1:
				((Form)this).TopMost = true;
				num = 2;
				break;
			case 2:
				((Form)this).ShowInTaskbar = false;
				num = 3;
				break;
			case 3:
				((Control)this).BackColor = Color.Black;
				num = 4;
				break;
			case 4:
				((Form)this).TransparencyKey = Color.Black;
				num = 5;
				break;
			case 5:
				((Form)this).Size = new Size(250, 60);
				num = 6;
				break;
			case 6:
				((Form)this).Opacity = 0.8;
				num = 7;
				break;
			case 7:
				((Control)this).SetStyle((ControlStyles)139266, true);
				num = 8;
				break;
			}
		}
	}

	private void _FDD3()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		this.m__FDD3 = new Timer();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDD3.Interval = 50;
				num = 1;
				break;
			case 1:
				this.m__FDD3.Tick += _FDD0;
				num = 2;
				break;
			case 2:
				this.m__FDD3.Start();
				num = 3;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		this.m__FDD4 += 5;
		for (int num = 0; num == 0; num = 1)
		{
			if (this.m__FDD4 > ((Control)this).Width)
			{
				this.m__FDD4 = -((Control)this).Width;
			}
			((Control)this).Invalidate();
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		BufferedGraphics val = BufferedGraphicsManager.Current.Allocate(e.Graphics, ((Control)this).ClientRectangle);
		try
		{
			Graphics graphics = val.Graphics;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 0:
					graphics.Clear(Color.FromArgb(100, 34, 36, 49));
					num = 1;
					break;
				case 1:
					_FDD0(graphics);
					num = 2;
					break;
				case 2:
					_FDD1(graphics);
					num = 3;
					break;
				case 3:
					val.Render(e.Graphics);
					num = 4;
					break;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD0(Graphics _FDD0)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		_FDD0.SmoothingMode = (SmoothingMode)4;
		for (int num = 0; num == 0; num = 1)
		{
			_FDD0.TextRenderingHint = (TextRenderingHint)5;
		}
		LinearGradientBrush val = new LinearGradientBrush(new Point(this.m__FDD4, 0), new Point(this.m__FDD4 + ((Control)this).Width, 0), Color.FromArgb(78, 184, 206), Color.FromArgb(200, 255, 255));
		try
		{
			StringFormat val2 = new StringFormat
			{
				Alignment = (StringAlignment)1,
				LineAlignment = (StringAlignment)1
			};
			int num2 = 0;
			RectangleF rectangleF2 = default(RectangleF);
			RectangleF rectangleF = default(RectangleF);
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 0:
					rectangleF2 = new RectangleF(0f, 0f, ((Control)this).Width, (float)((Control)this).Height * 0.4f);
					num2 = 1;
					break;
				case 1:
					rectangleF = new RectangleF(0f, (float)((Control)this).Height * 0.4f, ((Control)this).Width, (float)((Control)this).Height * 0.3f);
					num2 = 2;
					break;
				case 2:
					_FDD0.DrawString(this.m__FDD0, new Font("Courier New", 14f, (FontStyle)1), (Brush)(object)val, rectangleF2, val2);
					num2 = 3;
					break;
				case 3:
					_FDD0.DrawString(this.m__FDD1, new Font("Courier New", 10f, (FontStyle)0), (Brush)(object)val, rectangleF, val2);
					num2 = 4;
					break;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD1(Graphics _FDD0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		_FDD0.SmoothingMode = (SmoothingMode)4;
		for (int num = 0; num == 0; num = 1)
		{
			_FDD0.TextRenderingHint = (TextRenderingHint)5;
		}
		Brush val = (Brush)new SolidBrush(this.m__FDD5 ? Color.Yellow : Color.White);
		try
		{
			StringFormat val2 = new StringFormat
			{
				Alignment = (StringAlignment)1,
				LineAlignment = (StringAlignment)2
			};
			int num2 = 0;
			RectangleF rectangleF = default(RectangleF);
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 0:
					rectangleF = new RectangleF(0f, (float)((Control)this).Height * 0.7f, ((Control)this).Width, (float)((Control)this).Height * 0.3f);
					num2 = 1;
					break;
				case 1:
					_FDD0.DrawString(this.m__FDD2, new Font("Arial", 10f, (FontStyle)1), val, rectangleF, val2);
					num2 = 2;
					break;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void _FDD0(IntPtr _FDD0)
	{
		if (!(_FDD0 != IntPtr.Zero))
		{
			return;
		}
		_FDD2 obj = default(_FDD2);
		int num = 0;
		_FDD2 lpPoint = default(_FDD2);
		_FDD1 lpRect = default(_FDD1);
		while (true)
		{
			switch (num)
			{
			case 0:
				obj._FDD0 = 0;
				num = 1;
				break;
			case 1:
				obj._FDD1 = 0;
				num = 2;
				break;
			case 2:
				lpPoint = obj;
				num = 3;
				break;
			case 3:
			{
				GetWindowRect(_FDD0, out var _);
				num = 4;
				break;
			}
			case 4:
				GetClientRect(_FDD0, out lpRect);
				num = 5;
				break;
			case 5:
				ClientToScreen(_FDD0, ref lpPoint);
				num = 6;
				break;
			case 6:
				((Form)this).Location = new Point(lpPoint._FDD0, lpPoint._FDD1);
				num = 7;
				break;
			default:
				((Form)this).Size = new Size(Math.Min(250, lpRect._FDD2 - lpRect._FDD0), 60);
				return;
			}
		}
	}

	public void _FDD0(string _FDD0, string _FDD1)
	{
		this.m__FDD0 = _FDD0;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDD1 = _FDD1;
				num = 1;
				break;
			case 1:
				((Control)this).Invalidate();
				num = 2;
				break;
			}
		}
	}

	public void _FDD0(bool _FDD0)
	{
		this.m__FDD5 = _FDD0;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				_FDD6 = DateTime.Now;
				num = 1;
				break;
			case 1:
				((Control)this).Invalidate();
				num = 2;
				break;
			}
		}
	}

	protected void _FDD4()
	{
		int num;
		if (m__FDD8 != IntPtr.Zero)
		{
			UnhookWindowsHookEx(m__FDD8);
			num = 0;
			goto IL_0022;
		}
		goto IL_003c;
		IL_003c:
		Timer obj = this.m__FDD3;
		if (obj == null)
		{
			num = 1;
		}
		else
		{
			((Component)(object)obj).Dispose();
			num = 2;
		}
		goto IL_0022;
		IL_0022:
		switch (num)
		{
		default:
			return;
		case 0:
			break;
		case 1:
			return;
		}
		m__FDD8 = IntPtr.Zero;
		goto IL_003c;
	}

	protected override void Dispose(bool disposing)
	{
		if (true)
		{
		}
		if (disposing && _FDDA != null)
		{
			_FDDA.Dispose();
		}
		if (disposing)
		{
			_FDD4();
		}
		((Form)this).Dispose(disposing);
	}

	private void _FDD5()
	{
		((Control)this).SuspendLayout();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
				num = 1;
				break;
			case 1:
				((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
				num = 2;
				break;
			case 2:
				((Form)this).ClientSize = new Size(250, 60);
				num = 3;
				break;
			case 3:
				((Control)this).Name = "OverlayForm";
				num = 4;
				break;
			case 4:
				((Control)this).Text = "OverlayForm";
				num = 5;
				break;
			case 5:
				((Control)this).ResumeLayout(false);
				num = 6;
				break;
			}
		}
	}
}
public class _FDD9
{
	private delegate IntPtr _FDD0(int nCode, IntPtr wParam, IntPtr lParam);

	private _FDD8 m__FDD0;

	private Timer m__FDD1;

	private Timer m__FDD2;

	private Timer m__FDD3;

	private IntPtr m__FDD4;

	private _FDDF m__FDD5;

	private bool m__FDD6;

	private bool m__FDD7;

	private _FDD0 m__FDD8;

	public bool _FDD0
	{
		get
		{
			return this.m__FDD7;
		}
		private set
		{
			this.m__FDD7 = value;
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr SetWindowsHookEx(int idHook, _FDD0 lpfn, IntPtr hMod, uint dwThreadId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool UnhookWindowsHookEx(IntPtr hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string lpModuleName);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsWindow(IntPtr hWnd);

	public _FDD9(_FDDF _FDD0)
	{
		if (true)
		{
		}
		this.m__FDD4 = IntPtr.Zero;
		base._002Ector();
		this.m__FDD5 = _FDD0;
		this.m__FDD0 = new _FDD8();
		_FDD1();
		_FDD2();
		_FDD3();
		this.m__FDD8 = this._FDD0;
		this.m__FDD4 = this._FDD0(this.m__FDD8);
	}

	private void _FDD1()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		this.m__FDD1 = new Timer
		{
			Interval = 100
		};
		for (int num = 0; num == 0; num = 1)
		{
			this.m__FDD1.Tick += _FDD2;
		}
	}

	private void _FDD2()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		this.m__FDD2 = new Timer
		{
			Interval = 200
		};
		for (int num = 0; num == 0; num = 1)
		{
			this.m__FDD2.Tick += _FDD1;
		}
	}

	private void _FDD3()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		this.m__FDD3 = new Timer
		{
			Interval = 1000
		};
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDD3.Tick += _FDD0;
				num = 1;
				break;
			case 1:
				this.m__FDD3.Start();
				num = 2;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		if (true)
		{
		}
		if (this.m__FDD6 && (!((Control)this.m__FDD0).Visible || !_FDD4()))
		{
			_FDD5();
		}
	}

	private bool _FDD4()
	{
		if (true)
		{
		}
		if (this.m__FDD0 != null && ((Control)this.m__FDD0).Handle != IntPtr.Zero)
		{
			return IsWindow(((Control)this.m__FDD0).Handle);
		}
		return false;
	}

	private void _FDD5()
	{
		try
		{
			Timer obj = this.m__FDD1;
			int num;
			if (obj == null)
			{
				num = 0;
				goto IL_000e;
			}
			obj.Stop();
			goto IL_003b;
			IL_004f:
			Timer obj2 = this.m__FDD3;
			if (obj2 == null)
			{
				num = 2;
				goto IL_000e;
			}
			obj2.Stop();
			goto IL_0063;
			IL_0077:
			this._FDD0 = true;
			num = 4;
			goto IL_000e;
			IL_000e:
			Process[] processesByName = default(Process[]);
			int i = default(int);
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 0:
					break;
				case 1:
					goto IL_004f;
				case 2:
					goto IL_0063;
				case 3:
					goto IL_0077;
				case 4:
					processesByName = Process.GetProcessesByName("Mimicry");
					num = 5;
					continue;
				case 5:
					i = 0;
					num = 6;
					continue;
				case 6:
					for (; i < processesByName.Length; i++)
					{
						Process process = processesByName[i];
						try
						{
							process.Kill();
						}
						catch (Exception)
						{
						}
					}
					Application.Exit();
					num = 7;
					continue;
				}
				break;
			}
			goto IL_003b;
			IL_003b:
			Timer obj3 = this.m__FDD2;
			if (obj3 == null)
			{
				num = 1;
				goto IL_000e;
			}
			obj3.Stop();
			goto IL_004f;
			IL_0063:
			_FDD8 obj4 = this.m__FDD0;
			if (obj4 == null)
			{
				num = 3;
				goto IL_000e;
			}
			obj4._FDD1();
			goto IL_0077;
		}
		catch (Exception)
		{
			do
			{
				Process.GetCurrentProcess().Kill();
			}
			while (1 == 0);
		}
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		this.m__FDD0._FDD0(_FDD0: false);
		for (int num = 0; num == 0; num = 1)
		{
			this.m__FDD2.Stop();
		}
	}

	public void _FDD6()
	{
		this.m__FDD1.Start();
	}

	public void _FDD7()
	{
		this.m__FDD1.Stop();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this.m__FDD0).Hide();
				num = 1;
				break;
			case 1:
				this.m__FDD6 = false;
				num = 2;
				break;
			}
		}
	}

	public void _FDD1(bool _FDD0)
	{
		int num;
		if (_FDD0)
		{
			_FDD6();
			num = 0;
		}
		else
		{
			_FDD7();
			num = 1;
		}
		if (num == 0)
		{
		}
	}

	private void _FDD2(object _FDD0, EventArgs _FDD1)
	{
		int num;
		int lpdwProcessId = default(int);
		if (this.m__FDD5._FDD3)
		{
			if (!((Control)this.m__FDD0).Visible)
			{
				return;
			}
			((Control)this.m__FDD0).Hide();
			num = 0;
		}
		else
		{
			GetWindowThreadProcessId(GetForegroundWindow(), out lpdwProcessId);
			num = 1;
		}
		Process process = default(Process);
		while (true)
		{
			switch (num)
			{
			case 0:
				this.m__FDD6 = false;
				return;
			case 1:
				process = Process.GetProcessesByName("Mimicry").FirstOrDefault();
				num = 2;
				break;
			case 2:
				if (process != null && process.Id == lpdwProcessId)
				{
					if (!((Control)this.m__FDD0).Visible)
					{
						((Control)this.m__FDD0).Show();
					}
					this.m__FDD0._FDD0(process.MainWindowHandle);
					num = 3;
				}
				else
				{
					if (!((Control)this.m__FDD0).Visible)
					{
						return;
					}
					((Control)this.m__FDD0).Hide();
					num = 5;
				}
				break;
			case 3:
				this.m__FDD6 = true;
				num = 4;
				break;
			case 4:
				return;
			default:
				this.m__FDD6 = false;
				return;
			}
		}
	}

	public void _FDD8()
	{
		Timer obj = this.m__FDD1;
		int num;
		if (obj == null)
		{
			num = 0;
			goto IL_000e;
		}
		obj.Stop();
		goto IL_0034;
		IL_0048:
		Timer obj2 = this.m__FDD3;
		if (obj2 == null)
		{
			num = 2;
			goto IL_000e;
		}
		obj2.Stop();
		goto IL_005c;
		IL_0070:
		UnhookWindowsHookEx(this.m__FDD4);
		num = 4;
		goto IL_000e;
		IL_000e:
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				break;
			case 1:
				goto IL_0048;
			case 2:
				goto IL_005c;
			case 3:
				goto IL_0070;
			case 4:
				goto IL_007f;
			case 5:
				return;
			}
			break;
			IL_007f:
			_FDD8 obj3 = this.m__FDD0;
			if (obj3 == null)
			{
				num = 5;
				continue;
			}
			((Form)obj3).Close();
			num = 6;
		}
		goto IL_0034;
		IL_0034:
		Timer obj4 = this.m__FDD2;
		if (obj4 == null)
		{
			num = 1;
			goto IL_000e;
		}
		obj4.Stop();
		goto IL_0048;
		IL_005c:
		_FDD8 obj5 = this.m__FDD0;
		if (obj5 == null)
		{
			num = 3;
			goto IL_000e;
		}
		obj5._FDD1();
		goto IL_0070;
	}

	private IntPtr _FDD0(_FDD0 _FDD0)
	{
		if (true)
		{
		}
		using Process process = Process.GetCurrentProcess();
		using ProcessModule processModule = process.MainModule;
		return SetWindowsHookEx(13, _FDD0, GetModuleHandle(processModule.ModuleName), 0u);
	}

	private IntPtr _FDD0(int _FDD0, IntPtr _FDD1, IntPtr _FDD2)
	{
		if (true)
		{
		}
		if (_FDD0 >= 0 && (_FDD1 == (IntPtr)256 || _FDD1 == (IntPtr)257) && Marshal.ReadInt32(_FDD2) == 89 && _FDD1 == (IntPtr)256)
		{
			this.m__FDD0._FDD0(_FDD0: true);
			this.m__FDD2.Start();
		}
		return CallNextHookEx(IntPtr.Zero, _FDD0, _FDD1, _FDD2);
	}

	public bool _FDD9()
	{
		return ((Control)this.m__FDD0).Visible;
	}

	public void _FDD0(string _FDD0, string _FDD1)
	{
		if (true)
		{
		}
		this.m__FDD0._FDD0(_FDD0, _FDD1);
	}

	public void _FDD0(IntPtr _FDD0)
	{
		this.m__FDD0._FDD0(_FDD0);
	}

	public void _FDDA()
	{
		Timer obj = this.m__FDD1;
		int num;
		if (obj == null)
		{
			num = 0;
			goto IL_000e;
		}
		((Component)(object)obj).Dispose();
		goto IL_0030;
		IL_0079:
		this.m__FDD4 = IntPtr.Zero;
		goto IL_0084;
		IL_0044:
		Timer obj2 = this.m__FDD3;
		if (obj2 == null)
		{
			num = 2;
			goto IL_000e;
		}
		((Component)(object)obj2).Dispose();
		goto IL_0058;
		IL_000e:
		switch (num)
		{
		default:
			return;
		case 0:
			break;
		case 1:
			goto IL_0044;
		case 2:
			goto IL_0058;
		case 3:
			goto IL_0079;
		case 4:
			return;
		}
		goto IL_0030;
		IL_0030:
		Timer obj3 = this.m__FDD2;
		if (obj3 == null)
		{
			num = 1;
			goto IL_000e;
		}
		((Component)(object)obj3).Dispose();
		goto IL_0044;
		IL_0058:
		if (this.m__FDD4 != IntPtr.Zero)
		{
			UnhookWindowsHookEx(this.m__FDD4);
			num = 3;
			goto IL_000e;
		}
		goto IL_0084;
		IL_0084:
		_FDD8 obj4 = this.m__FDD0;
		if (obj4 == null)
		{
			num = 4;
		}
		else
		{
			((Component)(object)obj4).Dispose();
			num = 5;
		}
		goto IL_000e;
	}
}
public class _FDDA : Form
{
	private RichTextBox m__FDD0;

	private Button m__FDD1;

	private Timer _FDD2;

	private int _FDD3;

	public _FDDA()
	{
		if (true)
		{
		}
		_FDD3 = 10;
		((Form)this)._002Ector();
		_FDD0();
	}

	private void _FDD0()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected O, but got Unknown
		((Form)this).Size = new Size(400, 300);
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Form)this).FormBorderStyle = (FormBorderStyle)0;
				num = 1;
				break;
			case 1:
				((Form)this).StartPosition = (FormStartPosition)4;
				num = 2;
				break;
			case 2:
				((Control)this).BackColor = Color.FromArgb(15, 5, 30);
				num = 3;
				break;
			case 3:
				((Control)this).DoubleBuffered = true;
				num = 4;
				break;
			case 4:
				((Control)this).Paint += new PaintEventHandler(_FDD0);
				num = 5;
				break;
			case 5:
				this.m__FDD0 = new RichTextBox
				{
					Size = new Size(380, 220),
					Location = new Point(10, 10),
					BackColor = Color.FromArgb(40, 30, 70),
					ForeColor = Color.FromArgb(200, 150, 255),
					Font = new Font("Consolas", 10f),
					ReadOnly = true,
					BorderStyle = (BorderStyle)1
				};
				num = 6;
				break;
			case 6:
				((Control)this).Controls.Add((Control)(object)this.m__FDD0);
				num = 7;
				break;
			case 7:
				this.m__FDD1 = new Button
				{
					Text = "Close (10)",
					Size = new Size(100, 30),
					Location = new Point(150, 250),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.FromArgb(100, 0, 200),
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 12f, (FontStyle)1),
					Enabled = false
				};
				num = 8;
				break;
			case 8:
				((ButtonBase)this.m__FDD1).FlatAppearance.BorderSize = 0;
				num = 9;
				break;
			case 9:
				((Control)this.m__FDD1).Click += _FDD1;
				num = 10;
				break;
			case 10:
				((Control)this).Controls.Add((Control)(object)this.m__FDD1);
				num = 11;
				break;
			case 11:
				_FDD2 = new Timer
				{
					Interval = 1000
				};
				num = 12;
				break;
			case 12:
				_FDD2.Tick += _FDD0;
				num = 13;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, Color.FromArgb(15, 5, 30), Color.FromArgb(40, 20, 60), 90f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void _FDD0(string _FDD0)
	{
		int num;
		if (((Control)this.m__FDD0).InvokeRequired)
		{
			((Control)this.m__FDD0).Invoke((Delegate)new Action<string>(this._FDD0), new object[1] { _FDD0 });
			num = 0;
		}
		else
		{
			((TextBoxBase)this.m__FDD0).AppendText(_FDD0 + Environment.NewLine);
			num = 1;
		}
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				((TextBoxBase)this.m__FDD0).ScrollToCaret();
				num = 2;
				break;
			}
		}
	}

	public void _FDD1()
	{
		_FDD0("Патчинг успешно завершен!");
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this.m__FDD1).Enabled = true;
				num = 1;
				break;
			case 1:
				_FDD2.Start();
				num = 2;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		_FDD3--;
		for (int num = 0; num == 0; num = 1)
		{
			((Control)this.m__FDD1).Text = $"Close ({_FDD3})";
		}
		if (_FDD3 <= 0)
		{
			((Form)this).Close();
		}
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}
}
public class _FDDB
{
	[Serializable]
	private sealed class _FDD0
	{
		public static readonly _FDD0 _FDD0 = new _FDD0();

		public static Func<TypeDefinition, bool> _FDD1;

		public static Func<PropertyDefinition, bool> _FDD2;

		public static Func<FieldDefinition, bool> _FDD3;

		public static Func<FieldDefinition, bool> _FDD4;

		public static Func<FieldDefinition, bool> _FDD5;

		public static Func<MethodDefinition, bool> _FDD6;

		public static Func<MethodDefinition, bool> _FDD7;

		public static Func<FieldDefinition, bool> _FDD8;

		public static Func<FieldDefinition, bool> _FDD9;

		public static Func<FieldDefinition, bool> _FDDA;

		public static Func<PropertyDefinition, bool> _FDDB;

		public static Func<MethodDefinition, bool> _FDDC;

		public static Func<PropertyDefinition, bool> _FDDD;

		public static Func<PropertyDefinition, bool> _FDDE;

		public static Func<FieldDefinition, bool> _FDDF;

		public static Func<MethodDefinition, bool> _FDE0;

		public static Func<MethodDefinition, bool> _FDE1;

		public static Func<MethodDefinition, bool> _FDE2;

		public static Func<TypeReference, bool> _FDE3;

		public static Func<MethodDefinition, bool> _FDE4;

		public static Func<MethodDefinition, bool> _FDE5;

		internal bool _FDD0(TypeDefinition _FDD0)
		{
			if (true)
			{
			}
			if (((MemberReference)_FDD0).Name == "Player")
			{
				return ((TypeReference)_FDD0).Namespace == "Photon.Realtime";
			}
			return false;
		}

		internal bool _FDD0(PropertyDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "NickName";
		}

		internal bool _FDD0(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "nickName";
		}

		internal bool _FDD1(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "IsLocal";
		}

		internal bool _FDD2(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "humanSpeed";
		}

		internal bool _FDD0(MethodDefinition _FDD0)
		{
			if (true)
			{
			}
			if (_FDD0.IsStatic)
			{
				return _FDD0.IsConstructor;
			}
			return false;
		}

		internal bool _FDD1(MethodDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "Start";
		}

		internal bool _FDD3(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "photonView";
		}

		internal bool _FDD4(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "skillController";
		}

		internal bool _FDD5(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "healthAttribute";
		}

		internal bool _FDD1(PropertyDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "Owner";
		}

		internal bool _FDD2(MethodDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "UpgradeSkill";
		}

		internal bool _FDD2(PropertyDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "MaxValue";
		}

		internal bool _FDD3(PropertyDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "Value";
		}

		internal bool _FDD6(FieldDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "gender";
		}

		internal bool _FDD3(MethodDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "SetAudioClipsByGender";
		}

		internal bool _FDD4(MethodDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "Start";
		}

		internal bool _FDD5(MethodDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "Update";
		}

		internal bool _FDD0(TypeReference _FDD0)
		{
			return ((MemberReference)_FDD0).FullName == "UnityEngine.Input";
		}

		internal bool _FDD6(MethodDefinition _FDD0)
		{
			if (true)
			{
			}
			if (((MemberReference)_FDD0).Name == "GetKeyDown" && ((MethodReference)_FDD0).Parameters.Count == 1)
			{
				return ((MemberReference)((ParameterReference)((MethodReference)_FDD0).Parameters[0]).ParameterType).FullName == "UnityEngine.KeyCode";
			}
			return false;
		}

		internal bool _FDD7(MethodDefinition _FDD0)
		{
			return ((MemberReference)_FDD0).Name == "GenerateWeapons";
		}
	}

	private _FDD6 m__FDD0;

	public _FDDB(_FDD6 _FDD0)
	{
		if (true)
		{
		}
		base._002Ector();
		this.m__FDD0 = _FDD0;
	}

	public bool _FDD0(string _FDD0)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		int num;
		string text = default(string);
		if (this.m__FDD0._FDD1())
		{
			MessageBox.Show("Пожалуйста, закройте игру перед изменением ника.", "Игра запущена", (MessageBoxButtons)0, (MessageBoxIcon)48);
			num = 0;
		}
		else
		{
			text = Path.Combine(this.m__FDD0._FDD4(), "Mimicry_Data", "Managed", "PhotonRealtime.dll");
			num = 1;
		}
		string text2 = default(string);
		ReaderParameters val3 = default(ReaderParameters);
		PropertyDefinition val5 = default(PropertyDefinition);
		bool result = default(bool);
		while (true)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				text2 = text + ".backup";
				num = 2;
				break;
			case 2:
				if (!File.Exists(text))
				{
					MessageBox.Show("Файл PhotonRealtime.dll не найден.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
					num = 3;
					break;
				}
				try
				{
					if (!File.Exists(text2))
					{
						File.Copy(text, text2);
					}
					DefaultAssemblyResolver val = new DefaultAssemblyResolver();
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((BaseAssemblyResolver)val).AddSearchDirectory(Path.GetDirectoryName(text));
							num2 = 1;
							continue;
						case 1:
							val3 = new ReaderParameters
							{
								ReadWrite = true,
								AssemblyResolver = (IAssemblyResolver)(object)val
							};
							num2 = 2;
							continue;
						default:
						{
							AssemblyDefinition val2 = AssemblyDefinition.ReadAssembly(text, val3);
							try
							{
								TypeDefinition val4 = val2.MainModule.GetTypes().FirstOrDefault((Func<TypeDefinition, bool>)_FDDB._FDD0._FDD0._FDD0);
								int num3 = 0;
								while (true)
								{
									switch (num3)
									{
									case 0:
										if (val4 == null)
										{
											MessageBox.Show("Класс Photon.Realtime.Player не найден.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
											num3 = 1;
										}
										else
										{
											val5 = ((IEnumerable<PropertyDefinition>)val4.Properties).FirstOrDefault((Func<PropertyDefinition, bool>)_FDDB._FDD0._FDD0._FDD0);
											num3 = 3;
										}
										continue;
									case 1:
										result = false;
										num3 = 2;
										continue;
									case 2:
										break;
									case 3:
										if (val5 == null)
										{
											MessageBox.Show("Свойство NickName не найдено.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
											num3 = 4;
										}
										else
										{
											this._FDD0(val5, val2, _FDD0);
											num3 = 6;
										}
										continue;
									case 4:
										result = false;
										num3 = 5;
										continue;
									case 5:
										break;
									case 6:
										val2.Write();
										num3 = 7;
										continue;
									case 7:
										result = true;
										num3 = 8;
										continue;
									}
									break;
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
							break;
						}
						}
						break;
					}
				}
				catch (Exception ex)
				{
					int num4 = 0;
					while (true)
					{
						switch (num4)
						{
						case 0:
							MessageBox.Show("Ошибка при патчинге: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
							num4 = 1;
							continue;
						case 1:
							result = false;
							num4 = 2;
							continue;
						}
						break;
					}
				}
				return result;
			default:
				return false;
			}
		}
	}

	private void _FDD0(PropertyDefinition _FDD0, AssemblyDefinition _FDD1, string _FDD2)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		MethodDefinition getMethod = _FDD0.GetMethod;
		MethodDefinition setMethod = _FDD0.SetMethod;
		FieldDefinition val = ((IEnumerable<FieldDefinition>)_FDD0.DeclaringType.Fields).First(_FDDB._FDD0._FDD0._FDD0);
		getMethod.Body.Instructions.Clear();
		ILProcessor iLProcessor = getMethod.Body.GetILProcessor();
		iLProcessor.Emit(OpCodes.Ldarg_0);
		iLProcessor.Emit(OpCodes.Ldfld, (FieldReference)(object)val);
		iLProcessor.Emit(OpCodes.Ret);
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				setMethod.Body.Instructions.Clear();
				num = 1;
				break;
			case 1:
			{
				ILProcessor iLProcessor2 = setMethod.Body.GetILProcessor();
				Instruction val2 = Instruction.Create(OpCodes.Ldarg_0);
				iLProcessor2.Emit(OpCodes.Ldarg_0);
				iLProcessor2.Emit(OpCodes.Ldfld, (FieldReference)(object)((IEnumerable<FieldDefinition>)_FDD0.DeclaringType.Fields).First(_FDDB._FDD0._FDD0._FDD1));
				iLProcessor2.Emit(OpCodes.Brfalse, val2);
				iLProcessor2.Emit(OpCodes.Ldarg_0);
				iLProcessor2.Emit(OpCodes.Ldstr, _FDD2);
				iLProcessor2.Emit(OpCodes.Stfld, (FieldReference)(object)val);
				iLProcessor2.Emit(OpCodes.Ret);
				iLProcessor2.Append(val2);
				iLProcessor2.Emit(OpCodes.Ldarg_1);
				iLProcessor2.Emit(OpCodes.Stfld, (FieldReference)(object)val);
				iLProcessor2.Emit(OpCodes.Ret);
				num = 2;
				break;
			}
			}
		}
	}

	public void _FDD0()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		if (this.m__FDD0._FDD1())
		{
			MessageBox.Show("Пожалуйста, закройте игру перед патчингом.", "Игра запущена", (MessageBoxButtons)0, (MessageBoxIcon)48);
			return;
		}
		_FDD3 obj = new _FDD3();
		try
		{
			if ((int)((Form)obj).ShowDialog() != 1)
			{
				return;
			}
			string text = Path.Combine(this.m__FDD0._FDD4(), "Mimicry_Data", "Managed", "Assembly-CSharp.dll");
			int num = 0;
			string text2 = default(string);
			_FDDA obj2 = default(_FDDA);
			ReaderParameters val3 = default(ReaderParameters);
			while (true)
			{
				switch (num)
				{
				case 0:
					text2 = text + ".backup";
					num = 1;
					continue;
				case 1:
					if (!File.Exists(text))
					{
						MessageBox.Show("Файл Assembly-CSharp.dll не найден.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
						num = 2;
					}
					else
					{
						obj2 = new _FDDA();
						num = 3;
					}
					continue;
				case 2:
					return;
				}
				((Control)obj2).Show();
				try
				{
					if (!File.Exists(text2))
					{
						File.Copy(text, text2);
					}
					DefaultAssemblyResolver val = new DefaultAssemblyResolver();
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							return;
						case 0:
							((BaseAssemblyResolver)val).AddSearchDirectory(Path.GetDirectoryName(text));
							num2 = 1;
							break;
						case 1:
							val3 = new ReaderParameters
							{
								ReadWrite = true,
								AssemblyResolver = (IAssemblyResolver)(object)val
							};
							num2 = 2;
							break;
						case 2:
						{
							AssemblyDefinition val2 = AssemblyDefinition.ReadAssembly(text, val3);
							try
							{
								if (obj._FDD0)
								{
									_FDD0(val2, obj2);
								}
								if (obj._FDD1)
								{
									_FDD1(val2, obj2);
								}
								if (obj._FDD2)
								{
									_FDD2(val2, obj2);
								}
								if (obj._FDD3)
								{
									_FDD3(val2, obj2);
								}
								val2.Write();
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
							obj2._FDD1();
							num2 = 3;
							break;
						}
						}
					}
				}
				catch (Exception ex)
				{
					int num3 = 0;
					while (true)
					{
						switch (num3)
						{
						default:
							return;
						case 0:
							MessageBox.Show("Ошибка при патчинге: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
							num3 = 1;
							break;
						case 1:
							((Form)obj2).Close();
							num3 = 2;
							break;
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)obj)?.Dispose();
		}
	}

	private void _FDD0(AssemblyDefinition _FDD0, _FDDA _FDD1)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		TypeDefinition type = _FDD0.MainModule.GetType("EuphoriaGames.Mimicry.Configuration");
		int num = 0;
		MethodDefinition val = default(MethodDefinition);
		ILProcessor iLProcessor = default(ILProcessor);
		Collection<Instruction> instructions = default(Collection<Instruction>);
		int num3 = default(int);
		object operand = default(object);
		float num2 = default(float);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				if (type == null)
				{
					_FDD1._FDD0("Целевой тип Configuration не найден.");
					num = 1;
				}
				else if (((IEnumerable<FieldDefinition>)type.Fields).FirstOrDefault((Func<FieldDefinition, bool>)_FDDB._FDD0._FDD0._FDD2) == null)
				{
					_FDD1._FDD0("Целевое поле humanSpeed не найдено.");
					num = 2;
				}
				else
				{
					val = ((IEnumerable<MethodDefinition>)type.Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD0);
					num = 3;
				}
				break;
			case 1:
				return;
			case 2:
				return;
			case 3:
				if (val == null)
				{
					_FDD1._FDD0("Статический конструктор не найден.");
					num = 4;
				}
				else
				{
					iLProcessor = val.Body.GetILProcessor();
					num = 5;
				}
				break;
			case 4:
				return;
			case 5:
				instructions = val.Body.Instructions;
				num = 6;
				break;
			case 6:
				num3 = 0;
				num = 7;
				break;
			case 8:
				if (operand is float)
				{
					num2 = (float)operand;
					num = 9;
					break;
				}
				goto IL_01aa;
			case 9:
				if (Math.Abs(num2 - 1.45f) < 0.0001f)
				{
					iLProcessor.Replace(instructions[num3], iLProcessor.Create(OpCodes.Ldc_R4, 7.1f));
					num = 10;
					break;
				}
				goto IL_01aa;
			case 10:
				_FDD1._FDD0("Значение humanSpeed изменено на 7.1f");
				num = 11;
				break;
			case 11:
				return;
			case 7:
				{
					if (num3 < instructions.Count)
					{
						if (instructions[num3].OpCode == OpCodes.Ldc_R4)
						{
							operand = instructions[num3].Operand;
							num = 8;
							break;
						}
						goto IL_01aa;
					}
					_FDD1._FDD0("Не удалось найти инструкцию Ldc_R4 1.45 для humanSpeed.");
					num = 12;
					break;
				}
				IL_01aa:
				num3++;
				goto case 7;
			}
		}
	}

	private void _FDD1(AssemblyDefinition _FDD0, _FDDA _FDD1)
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		TypeDefinition type = _FDD0.MainModule.GetType("EuphoriaGames.Mimicry.Character.MimicryHealth");
		int num = 0;
		MethodDefinition val4 = default(MethodDefinition);
		ILProcessor iLProcessor = default(ILProcessor);
		FieldDefinition val7 = default(FieldDefinition);
		FieldDefinition val8 = default(FieldDefinition);
		FieldDefinition val2 = default(FieldDefinition);
		PropertyDefinition val6 = default(PropertyDefinition);
		MethodDefinition val5 = default(MethodDefinition);
		PropertyDefinition val10 = default(PropertyDefinition);
		PropertyDefinition val9 = default(PropertyDefinition);
		FieldDefinition val3 = default(FieldDefinition);
		MethodDefinition val = default(MethodDefinition);
		while (true)
		{
			object obj;
			switch (num)
			{
			default:
				return;
			case 0:
				if (type == null)
				{
					_FDD1._FDD0("Целевой тип MimicryHealth не найден.");
					num = 1;
				}
				else
				{
					val4 = ((IEnumerable<MethodDefinition>)type.Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD1);
					num = 2;
				}
				break;
			case 1:
				return;
			case 2:
				if (val4 == null)
				{
					_FDD1._FDD0("Метод Start не найден.");
					num = 3;
				}
				else
				{
					iLProcessor = val4.Body.GetILProcessor();
					num = 4;
				}
				break;
			case 3:
				return;
			case 4:
				val4.Body.Instructions.Clear();
				num = 5;
				break;
			case 5:
				val7 = ((IEnumerable<FieldDefinition>)type.Fields).FirstOrDefault((Func<FieldDefinition, bool>)_FDDB._FDD0._FDD0._FDD3);
				num = 6;
				break;
			case 6:
				val8 = ((IEnumerable<FieldDefinition>)type.Fields).FirstOrDefault((Func<FieldDefinition, bool>)_FDDB._FDD0._FDD0._FDD4);
				num = 7;
				break;
			case 7:
				val2 = ((IEnumerable<FieldDefinition>)type.Fields).FirstOrDefault((Func<FieldDefinition, bool>)_FDDB._FDD0._FDD0._FDD5);
				num = 8;
				break;
			case 8:
				if (val7 != null)
				{
					iLProcessor.Emit(OpCodes.Ldarg_0);
					num = 9;
					break;
				}
				_FDD1._FDD0("Поле photonView не найдено.");
				goto case 12;
			case 9:
				iLProcessor.Emit(OpCodes.Ldfld, (FieldReference)(object)val7);
				num = 10;
				break;
			case 10:
				val6 = ((IEnumerable<PropertyDefinition>)((FieldReference)val7).FieldType.Resolve().Properties).FirstOrDefault((Func<PropertyDefinition, bool>)_FDDB._FDD0._FDD0._FDD1);
				num = 11;
				break;
			case 11:
				if (((val6 != null) ? val6.GetMethod : null) != null)
				{
					iLProcessor.Emit(OpCodes.Callvirt, _FDD0.MainModule.ImportReference((MethodReference)(object)val6.GetMethod));
				}
				iLProcessor.Emit(OpCodes.Stloc_0);
				num = 12;
				break;
			case 12:
				iLProcessor.Emit(OpCodes.Ldc_R4, float.PositiveInfinity);
				num = 13;
				break;
			case 13:
				iLProcessor.Emit(OpCodes.Stloc_1);
				num = 14;
				break;
			case 14:
				if (val8 != null)
				{
					iLProcessor.Emit(OpCodes.Ldarg_0);
					num = 15;
					break;
				}
				_FDD1._FDD0("Поле skillController не найдено.");
				goto case 21;
			case 15:
				iLProcessor.Emit(OpCodes.Ldfld, (FieldReference)(object)val8);
				num = 16;
				break;
			case 16:
				iLProcessor.Emit(OpCodes.Ldc_I4_0);
				num = 17;
				break;
			case 17:
				iLProcessor.Emit(OpCodes.Ldstr, "hp");
				num = 18;
				break;
			case 18:
				iLProcessor.Emit(OpCodes.Ldloca_S, (byte)1);
				num = 19;
				break;
			case 19:
				val5 = ((IEnumerable<MethodDefinition>)((FieldReference)val8).FieldType.Resolve().Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD2);
				num = 20;
				break;
			case 20:
				if (val5 != null)
				{
					iLProcessor.Emit(OpCodes.Callvirt, _FDD0.MainModule.ImportReference((MethodReference)(object)val5));
					num = 21;
					break;
				}
				goto case 21;
			case 21:
				if (val2 != null)
				{
					iLProcessor.Emit(OpCodes.Ldarg_0);
					num = 22;
					break;
				}
				_FDD1._FDD0("Поле healthAttribute не найдено.");
				goto case 30;
			case 22:
				iLProcessor.Emit(OpCodes.Ldfld, (FieldReference)(object)val2);
				num = 23;
				break;
			case 23:
				iLProcessor.Emit(OpCodes.Ldloc_1);
				num = 24;
				break;
			case 24:
				val10 = ((IEnumerable<PropertyDefinition>)((FieldReference)val2).FieldType.Resolve().Properties).FirstOrDefault((Func<PropertyDefinition, bool>)_FDDB._FDD0._FDD0._FDD2);
				num = 25;
				break;
			case 25:
				if (((val10 != null) ? val10.SetMethod : null) != null)
				{
					iLProcessor.Emit(OpCodes.Callvirt, _FDD0.MainModule.ImportReference((MethodReference)(object)val10.SetMethod));
				}
				iLProcessor.Emit(OpCodes.Ldarg_0);
				num = 26;
				break;
			case 26:
				iLProcessor.Emit(OpCodes.Ldfld, (FieldReference)(object)val2);
				num = 27;
				break;
			case 27:
				iLProcessor.Emit(OpCodes.Ldloc_1);
				num = 28;
				break;
			case 28:
				val9 = ((IEnumerable<PropertyDefinition>)((FieldReference)val2).FieldType.Resolve().Properties).FirstOrDefault((Func<PropertyDefinition, bool>)_FDDB._FDD0._FDD0._FDD3);
				num = 29;
				break;
			case 29:
				if (((val9 != null) ? val9.SetMethod : null) != null)
				{
					iLProcessor.Emit(OpCodes.Callvirt, _FDD0.MainModule.ImportReference((MethodReference)(object)val9.SetMethod));
					num = 30;
					break;
				}
				goto case 30;
			case 30:
				iLProcessor.Emit(OpCodes.Ldarg_0);
				num = 31;
				break;
			case 31:
				iLProcessor.Emit(OpCodes.Ldloc_0);
				num = 32;
				break;
			case 32:
			{
				TypeDefinition type2 = _FDD0.MainModule.GetType("EuphoriaGames.Mimicry.Character.Skins.SkinData");
				if (type2 == null)
				{
					num = 33;
					break;
				}
				obj = ((IEnumerable<FieldDefinition>)type2.Fields).FirstOrDefault((Func<FieldDefinition, bool>)_FDDB._FDD0._FDD0._FDD6);
				goto IL_054b;
			}
			case 33:
				obj = null;
				goto IL_054b;
			case 34:
				if (val3 != null)
				{
					iLProcessor.Emit(OpCodes.Ldfld, (FieldReference)(object)val3);
				}
				val = ((IEnumerable<MethodDefinition>)type.Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD3);
				num = 35;
				break;
			case 35:
				if (val != null)
				{
					iLProcessor.Emit(OpCodes.Call, (MethodReference)(object)val);
				}
				iLProcessor.Emit(OpCodes.Ret);
				num = 36;
				break;
			case 36:
				{
					_FDD1._FDD0("Метод Start успешно модифицирован для бессмертия.");
					num = 37;
					break;
				}
				IL_054b:
				val3 = (FieldDefinition)obj;
				num = 34;
				break;
			}
		}
	}

	private void _FDD2(AssemblyDefinition _FDD0, _FDDA _FDD1)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		TypeDefinition type = _FDD0.MainModule.GetType("EuphoriaGames.Mimicry.Character.Weapons.WeaponUpgrade");
		int num = 0;
		MethodDefinition val4 = default(MethodDefinition);
		ILProcessor iLProcessor = default(ILProcessor);
		List<Instruction> list = default(List<Instruction>);
		bool flag3 = default(bool);
		bool flag = default(bool);
		bool flag2 = default(bool);
		int num2 = default(int);
		MethodReference val3 = default(MethodReference);
		MethodReference val2 = default(MethodReference);
		MethodReference val = default(MethodReference);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				if (type == null)
				{
					_FDD1._FDD0("Целевой тип WeaponUpgrade не найден.");
					num = 1;
				}
				else
				{
					val4 = ((IEnumerable<MethodDefinition>)type.Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD4);
					num = 2;
				}
				break;
			case 1:
				return;
			case 2:
				if (val4 == null)
				{
					_FDD1._FDD0("Целевой метод Start не найден.");
					num = 3;
				}
				else
				{
					iLProcessor = val4.Body.GetILProcessor();
					num = 4;
				}
				break;
			case 3:
				return;
			case 4:
				list = ((IEnumerable<Instruction>)val4.Body.Instructions).ToList();
				num = 5;
				break;
			case 5:
				flag3 = false;
				num = 6;
				break;
			case 6:
				flag = false;
				num = 7;
				break;
			case 7:
				flag2 = false;
				num = 8;
				break;
			case 8:
				num2 = 0;
				num = 9;
				break;
			case 10:
				if (val3 != null)
				{
					if (((MemberReference)val3).Name == "set_DamageAmount")
					{
						if (num2 >= 2 && list[num2 - 1].OpCode == OpCodes.Call)
						{
							object operand2 = list[num2 - 1].Operand;
							val2 = (MethodReference)((operand2 is MethodReference) ? operand2 : null);
							num = 11;
							break;
						}
						goto IL_0215;
					}
					if (((MemberReference)val3).Name == "set_Spread" && num2 >= 2 && list[num2 - 1].OpCode == OpCodes.Call)
					{
						object operand3 = list[num2 - 1].Operand;
						val = (MethodReference)((operand3 is MethodReference) ? operand3 : null);
						num = 16;
						break;
					}
				}
				goto case 13;
			case 11:
				if (val2 != null && ((MemberReference)val2).Name == "op_Implicit" && list[num2 - 2].OpCode == OpCodes.Ldloc_0)
				{
					iLProcessor.Replace(list[num2 - 2], iLProcessor.Create(OpCodes.Ldc_R4, float.MaxValue));
					num = 12;
					break;
				}
				goto IL_0215;
			case 12:
				flag3 = true;
				num = 13;
				break;
			case 14:
				flag2 = true;
				num = 15;
				break;
			case 16:
				if (val != null && ((MemberReference)val).Name == "op_Implicit" && list[num2 - 2].OpCode == OpCodes.Ldloc_1)
				{
					iLProcessor.Replace(list[num2 - 2], iLProcessor.Create(OpCodes.Ldc_R4, 0f));
					num = 17;
					break;
				}
				goto case 13;
			case 17:
				flag = true;
				goto case 13;
			case 13:
			case 15:
				num2++;
				goto case 9;
			case 9:
				if (num2 < list.Count)
				{
					if (list[num2].OpCode == OpCodes.Callvirt)
					{
						object operand = list[num2].Operand;
						val3 = (MethodReference)((operand is MethodReference) ? operand : null);
						num = 10;
						break;
					}
					goto case 13;
				}
				if (flag3 && flag && flag2)
				{
					_FDD1._FDD0("Параметры оружия успешно модифицированы.");
					num = 18;
				}
				else
				{
					_FDD1._FDD0("Предупреждение: Параметры оружия не изменены, что-то сломалось.");
					num = 19;
				}
				break;
			case 18:
				return;
				IL_0215:
				if (num2 >= 1 && list[num2 - 1].OpCode == OpCodes.Ldloc_2)
				{
					iLProcessor.Replace(list[num2 - 1], iLProcessor.Create(OpCodes.Ldc_R4, float.MaxValue));
					num = 14;
					break;
				}
				goto case 13;
			}
		}
	}

	private void _FDD3(AssemblyDefinition _FDD0, _FDDA _FDD1)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		TypeDefinition type = _FDD0.MainModule.GetType("EuphoriaGames.Mimicry.Objects.Weapons.WeaponManager");
		int num = 0;
		MethodDefinition val = default(MethodDefinition);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				if (type == null)
				{
					_FDD1._FDD0("Целевой тип WeaponManager не найден.");
					num = 1;
				}
				else if (((IEnumerable<MethodDefinition>)type.Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD5) != null)
				{
					_FDD1._FDD0("Метод спавна пушек уже был пропатчен, тут всё ок.");
					num = 2;
				}
				else
				{
					val = new MethodDefinition("Update", (MethodAttributes)129, _FDD0.MainModule.TypeSystem.Void);
					num = 3;
				}
				break;
			case 1:
				return;
			case 2:
				return;
			case 3:
				type.Methods.Add(val);
				num = 4;
				break;
			case 4:
			{
				ILProcessor iLProcessor = val.Body.GetILProcessor();
				TypeReference val2 = _FDD0.MainModule.GetTypeReferences().FirstOrDefault((Func<TypeReference, bool>)_FDDB._FDD0._FDD0._FDD0);
				MethodReference val3 = _FDD0.MainModule.ImportReference((MethodReference)(object)((IEnumerable<MethodDefinition>)val2.Resolve().Methods).FirstOrDefault((Func<MethodDefinition, bool>)_FDDB._FDD0._FDD0._FDD6));
				MethodDefinition val4 = ((IEnumerable<MethodDefinition>)type.Methods).First(_FDDB._FDD0._FDD0._FDD7);
				iLProcessor.Emit(OpCodes.Ldc_I4, 121);
				iLProcessor.Emit(OpCodes.Call, val3);
				Instruction val5 = iLProcessor.Create(OpCodes.Ret);
				iLProcessor.Emit(OpCodes.Brfalse, val5);
				iLProcessor.Emit(OpCodes.Ldarg_0);
				iLProcessor.Emit(OpCodes.Call, (MethodReference)(object)val4);
				iLProcessor.Append(val5);
				num = 5;
				break;
			}
			case 5:
				_FDD1._FDD0("Метод спавна пушек успешно добавлен.");
				num = 6;
				break;
			}
		}
	}
}
internal static class _FDDC
{
	[STAThread]
	private static void _FDD0()
	{
		Application.EnableVisualStyles();
		for (int num = 0; num == 0; num = 1)
		{
			Application.SetCompatibleTextRenderingDefault(false);
		}
		if (_FDD1())
		{
			Application.Run((Form)(object)new _FDD7());
		}
	}

	private static bool _FDD1()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		string text = Path.Combine(Application.StartupPath, "Updater.exe");
		if (File.Exists(text))
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				Arguments = Process.GetCurrentProcess().Id.ToString(),
				UseShellExecute = false,
				CreateNoWindow = true
			});
			if (process != null)
			{
				process.WaitForExit();
				bool result = default(bool);
				for (int num = 0; num == 0; num = 1)
				{
					result = process.ExitCode == 0;
				}
				return result;
			}
		}
		else
		{
			MessageBox.Show("Updater.exe не найден. Автоматическое обновление недоступно.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
		}
		return true;
	}
}
public class _FDDD : Form
{
	private CheckBox m__FDD0;

	private CheckBox m__FDD1;

	private CheckBox m__FDD2;

	private TextBox m__FDD3;

	private Button m__FDD4;

	private Button m__FDD5;

	private Button _FDD6;

	private Panel _FDD7;

	private Label _FDD8;

	private bool _FDD9;

	private bool _FDDA;

	private bool _FDDB;

	private string _FDDC;

	private _FDDF m__FDDD;

	private IContainer _FDDE;

	public bool _FDD0
	{
		get
		{
			return _FDD9;
		}
		private set
		{
			_FDD9 = value;
		}
	}

	public bool _FDD1
	{
		get
		{
			return _FDDA;
		}
		private set
		{
			_FDDA = value;
		}
	}

	public bool _FDD2
	{
		get
		{
			return _FDDB;
		}
		private set
		{
			_FDDB = value;
		}
	}

	public string _FDD3
	{
		get
		{
			return _FDDC;
		}
		private set
		{
			_FDDC = value;
		}
	}

	public _FDDD(_FDDF _FDD0)
	{
		if (true)
		{
		}
		((Form)this)._002Ector();
		m__FDDD = _FDD0;
		this._FDD0 = _FDD0._FDD0;
		this._FDD1 = _FDD0._FDD1;
		this._FDD2 = _FDD0._FDD8;
		_FDD3 = _FDD0._FDD2;
		_FDD4();
	}

	private void _FDD4()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_0253: Expected O, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected O, but got Unknown
		//IL_02c1: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected O, but got Unknown
		//IL_0332: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected O, but got Unknown
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected O, but got Unknown
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected O, but got Unknown
		//IL_0462: Expected O, but got Unknown
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected O, but got Unknown
		//IL_0526: Expected O, but got Unknown
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected O, but got Unknown
		//IL_05cc: Expected O, but got Unknown
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Expected O, but got Unknown
		//IL_06da: Expected O, but got Unknown
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Expected O, but got Unknown
		((Control)this).Text = "Настройки";
		int num = 0;
		Button val = default(Button);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Form)this).Size = new Size(450, 350);
				num = 1;
				break;
			case 1:
				((Form)this).FormBorderStyle = (FormBorderStyle)0;
				num = 2;
				break;
			case 2:
				((Form)this).StartPosition = (FormStartPosition)4;
				num = 3;
				break;
			case 3:
				((Control)this).BackColor = Color.FromArgb(15, 5, 30);
				num = 4;
				break;
			case 4:
				((Control)this).DoubleBuffered = true;
				num = 5;
				break;
			case 5:
				((Control)this).Paint += new PaintEventHandler(_FDD0);
				num = 6;
				break;
			case 6:
				_FDD7 = new Panel
				{
					Size = new Size(450, 60),
					Dock = (DockStyle)1
				};
				num = 7;
				break;
			case 7:
				((Control)_FDD7).Paint += new PaintEventHandler(_FDD1);
				num = 8;
				break;
			case 8:
				_FDD8 = new Label
				{
					Text = "Настройки",
					Font = new Font("Arial", 18f, (FontStyle)1),
					ForeColor = Color.FromArgb(200, 100, 255),
					AutoSize = false,
					Size = new Size(450, 60),
					TextAlign = (ContentAlignment)32
				};
				num = 9;
				break;
			case 9:
				((Control)_FDD7).Controls.Add((Control)(object)_FDD8);
				num = 10;
				break;
			case 10:
				((Control)this).Controls.Add((Control)(object)_FDD7);
				num = 11;
				break;
			case 11:
				this.m__FDD0 = new CheckBox
				{
					Text = "Запускать игру при открытии программы",
					AutoSize = true,
					Location = new Point(30, 80),
					Checked = this._FDD0,
					ForeColor = Color.FromArgb(200, 150, 255),
					Font = new Font("Arial", 12f)
				};
				num = 12;
				break;
			case 12:
				this.m__FDD1 = new CheckBox
				{
					Text = "Закрывать игру при закрытии программы",
					AutoSize = true,
					Location = new Point(30, 110),
					Checked = this._FDD1,
					ForeColor = Color.FromArgb(200, 150, 255),
					Font = new Font("Arial", 12f)
				};
				num = 13;
				break;
			case 13:
				this.m__FDD2 = new CheckBox
				{
					Text = "Отображать худи Эдварда",
					AutoSize = true,
					Location = new Point(30, 140),
					Checked = this._FDD2,
					ForeColor = Color.FromArgb(200, 150, 255),
					Font = new Font("Arial", 12f)
				};
				num = 14;
				break;
			case 14:
				this.m__FDD2.CheckedChanged += _FDD0;
				num = 15;
				break;
			case 15:
				this.m__FDD3 = new TextBox
				{
					Text = _FDD3,
					Location = new Point(30, 180),
					Width = 290,
					Height = 30,
					Font = new Font("Arial", 12f),
					BackColor = Color.FromArgb(40, 30, 70),
					ForeColor = Color.FromArgb(200, 150, 255),
					BorderStyle = (BorderStyle)1
				};
				num = 16;
				break;
			case 16:
				this.m__FDD4 = new Button
				{
					Text = "Обзор",
					Location = new Point(340, 178),
					Width = 90,
					Height = 30,
					FlatStyle = (FlatStyle)0,
					BackColor = Color.FromArgb(100, 0, 200),
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 11f, (FontStyle)1)
				};
				num = 17;
				break;
			case 17:
				((ButtonBase)this.m__FDD4).FlatAppearance.BorderSize = 0;
				num = 18;
				break;
			case 18:
				((Control)this.m__FDD4).Click += _FDD1;
				num = 19;
				break;
			case 19:
				this.m__FDD5 = new Button
				{
					Text = "OK",
					DialogResult = (DialogResult)1,
					Location = new Point(230, 280),
					Size = new Size(90, 35),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.FromArgb(100, 0, 200),
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 12f, (FontStyle)1)
				};
				num = 20;
				break;
			case 20:
				((ButtonBase)this.m__FDD5).FlatAppearance.BorderSize = 0;
				num = 21;
				break;
			case 21:
				_FDD6 = new Button
				{
					Text = "Отмена",
					DialogResult = (DialogResult)2,
					Location = new Point(330, 280),
					Size = new Size(90, 35),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.FromArgb(100, 0, 200),
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 12f, (FontStyle)1)
				};
				num = 22;
				break;
			case 22:
				((ButtonBase)_FDD6).FlatAppearance.BorderSize = 0;
				num = 23;
				break;
			case 23:
				((Control)this).Controls.AddRange((Control[])(object)new Control[7]
				{
					(Control)this.m__FDD0,
					(Control)this.m__FDD1,
					(Control)this.m__FDD2,
					(Control)this.m__FDD3,
					(Control)this.m__FDD4,
					(Control)this.m__FDD5,
					(Control)_FDD6
				});
				num = 24;
				break;
			case 24:
				((Form)this).AcceptButton = (IButtonControl)(object)this.m__FDD5;
				num = 25;
				break;
			case 25:
				((Form)this).CancelButton = (IButtonControl)(object)_FDD6;
				num = 26;
				break;
			case 26:
				val = new Button
				{
					Text = "✕",
					Size = new Size(30, 30),
					Location = new Point(((Control)this).Width - 30, 0),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.Transparent,
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 12f)
				};
				num = 27;
				break;
			case 27:
				((ButtonBase)val).FlatAppearance.BorderSize = 0;
				num = 28;
				break;
			case 28:
				((Control)val).Click += _FDD2;
				num = 29;
				break;
			case 29:
				((Control)this).Controls.Add((Control)(object)val);
				num = 30;
				break;
			case 30:
				((Control)_FDD7).MouseDown += new MouseEventHandler(_FDD0);
				num = 31;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		if (true)
		{
		}
		if (((CheckBox)((_FDD0 is CheckBox) ? _FDD0 : null)).Checked)
		{
			((Control)new _FDE1((Form)(object)this)).Show();
		}
	}

	private void _FDD0(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, Color.FromArgb(15, 5, 30), Color.FromArgb(40, 20, 60), 90f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		FolderBrowserDialog val = new FolderBrowserDialog();
		try
		{
			val.Description = "Выберите папку с игрой, содержащую Mimicry.exe";
			if ((int)((CommonDialog)val).ShowDialog() == 1)
			{
				((Control)this.m__FDD3).Text = val.SelectedPath;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		((Form)this).OnFormClosing(e);
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 0:
				if ((int)((Form)this).DialogResult == 1)
				{
					this._FDD0 = this.m__FDD0.Checked;
					num = 1;
					break;
				}
				return;
			case 1:
				this._FDD1 = this.m__FDD1.Checked;
				num = 2;
				break;
			case 2:
				this._FDD2 = this.m__FDD2.Checked;
				num = 3;
				break;
			case 3:
				_FDD3 = ((Control)this.m__FDD3).Text;
				num = 4;
				break;
			case 4:
				m__FDDD._FDD0 = this._FDD0;
				num = 5;
				break;
			case 5:
				m__FDDD._FDD1 = this._FDD1;
				num = 6;
				break;
			case 6:
				m__FDDD._FDD8 = this._FDD2;
				num = 7;
				break;
			case 7:
				m__FDDD._FDD2 = _FDD3;
				num = 8;
				break;
			default:
				m__FDDD._FDDA();
				return;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (true)
		{
		}
		if (disposing && _FDDE != null)
		{
			_FDDE.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void _FDD5()
	{
		_FDDE = new Container();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
				num = 1;
				break;
			case 1:
				((Form)this).ClientSize = new Size(800, 450);
				num = 2;
				break;
			case 2:
				((Control)this).Text = "SettingsForm";
				num = 3;
				break;
			}
		}
	}

	private void _FDD1(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)_FDD7).ClientRectangle, Color.FromArgb(60, 0, 100), Color.FromArgb(0, 80, 120), 45f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)_FDD7).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD2(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}

	private void _FDD0(object _FDD0, MouseEventArgs _FDD1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		if ((int)_FDD1.Button == 1048576)
		{
			global::_FDDE.ReleaseCapture();
			global::_FDDE.SendMessage(((Control)this).Handle, 161, 2, 0);
		}
	}
}
internal static class _FDDE
{
	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	[DllImport("user32.dll")]
	public static extern bool ReleaseCapture();
}
public class _FDDF
{
	private sealed class _FDD0
	{
		public string _FDD0;

		internal bool _FDD0(string _FDD0)
		{
			if (true)
			{
			}
			return _FDD0.StartsWith(this._FDD0 + "=");
		}
	}

	private bool m__FDD0;

	private bool m__FDD1;

	private string m__FDD2;

	private bool m__FDD3;

	private string m__FDD4;

	private int m__FDD5;

	private bool m__FDD6;

	private string m__FDD7;

	private bool m__FDD8;

	private bool m__FDD9;

	public bool _FDD0
	{
		get
		{
			return this.m__FDD0;
		}
		set
		{
			this.m__FDD0 = value;
		}
	}

	public bool _FDD1
	{
		get
		{
			return this.m__FDD1;
		}
		set
		{
			this.m__FDD1 = value;
		}
	}

	public string _FDD2
	{
		get
		{
			return this.m__FDD2;
		}
		set
		{
			this.m__FDD2 = value;
		}
	}

	public bool _FDD3
	{
		get
		{
			return this.m__FDD3;
		}
		set
		{
			this.m__FDD3 = value;
		}
	}

	public string _FDD4
	{
		get
		{
			return this.m__FDD4;
		}
		set
		{
			this.m__FDD4 = value;
		}
	}

	public int _FDD5
	{
		get
		{
			return this.m__FDD5;
		}
		set
		{
			this.m__FDD5 = value;
		}
	}

	public bool _FDD6
	{
		get
		{
			return this.m__FDD6;
		}
		set
		{
			this.m__FDD6 = value;
		}
	}

	public string _FDD7
	{
		get
		{
			return this.m__FDD7;
		}
		set
		{
			this.m__FDD7 = value;
		}
	}

	public bool _FDD8
	{
		get
		{
			return this.m__FDD8;
		}
		set
		{
			this.m__FDD8 = value;
		}
	}

	public void _FDD9()
	{
		_FDDB();
		int num = 0;
		string[] array2 = default(string[]);
		int num2 = default(int);
		string[] array = default(string[]);
		string text = default(string);
		int length = default(int);
		char c = default(char);
		while (true)
		{
			switch (num)
			{
			case 0:
				if (File.Exists("settings.ini"))
				{
					array2 = File.ReadAllLines("settings.ini");
					num = 1;
					continue;
				}
				return;
			case 1:
				num2 = 0;
				num = 2;
				continue;
			case 3:
				if (array.Length == 2)
				{
					text = array[0];
					num = 4;
					continue;
				}
				goto default;
			case 4:
				if (text != null)
				{
					length = text.Length;
					num = 5;
					continue;
				}
				goto default;
			case 5:
				switch (length)
				{
				case 15:
					c = text[0];
					num = 6;
					continue;
				case 14:
					if (!(text == "AutoLaunchGame"))
					{
						break;
					}
					this._FDD0 = bool.Parse(array[1]);
					num = 7;
					continue;
				case 8:
					if (!(text == "GamePath"))
					{
						break;
					}
					_FDD2 = array[1];
					num = 9;
					continue;
				case 5:
					if (!(text == "isDev"))
					{
						break;
					}
					this.m__FDD9 = bool.Parse(array[1]);
					num = 10;
					continue;
				case 13:
					if (!(text == "EdwardOverlay"))
					{
						break;
					}
					_FDD3 = array[1].Equals("Off", StringComparison.OrdinalIgnoreCase);
					num = 11;
					continue;
				case 12:
					if (!(text == "LastNickname"))
					{
						break;
					}
					_FDD4 = array[1];
					num = 12;
					continue;
				case 22:
					if (!(text == "IsCertificateInstalled"))
					{
						break;
					}
					_FDD6 = bool.Parse(array[1]);
					num = 14;
					continue;
				case 21:
					if (!(text == "CertificateThumbprint"))
					{
						break;
					}
					_FDD7 = array[1];
					num = 15;
					continue;
				case 16:
					if (text == "ShowEdwardHoodie")
					{
						_FDD8 = bool.Parse(array[1]);
					}
					break;
				}
				goto default;
			case 6:
				switch (c)
				{
				case 'C':
					if (!(text == "CloseGameOnExit"))
					{
						break;
					}
					_FDD1 = bool.Parse(array[1]);
					num = 8;
					continue;
				case 'L':
					if (!(text == "LastColorPreset"))
					{
						break;
					}
					_FDD5 = int.Parse(array[1]);
					num = 13;
					continue;
				}
				goto default;
			default:
				num2++;
				break;
			case 2:
				break;
			}
			if (num2 < array2.Length)
			{
				array = array2[num2].Split(new char[1] { '=' });
				num = 3;
				continue;
			}
			_FDDA();
			break;
		}
	}

	public void _FDDA()
	{
		List<string> list = (File.Exists("settings.ini") ? new List<string>(File.ReadAllLines("settings.ini")) : new List<string>());
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				_FDD0(list, "AutoLaunchGame", this._FDD0.ToString());
				num = 1;
				break;
			case 1:
				_FDD0(list, "CloseGameOnExit", _FDD1.ToString());
				num = 2;
				break;
			case 2:
				_FDD0(list, "GamePath", _FDD2);
				num = 3;
				break;
			case 3:
				_FDD0(list, "LastNickname", _FDD4);
				num = 4;
				break;
			case 4:
				_FDD0(list, "LastColorPreset", _FDD5.ToString());
				num = 5;
				break;
			case 5:
				_FDD0(list, "IsCertificateInstalled", _FDD6.ToString());
				num = 6;
				break;
			case 6:
				_FDD0(list, "CertificateThumbprint", _FDD7 ?? "");
				num = 7;
				break;
			case 7:
				_FDD0(list, "ShowEdwardHoodie", _FDD8.ToString());
				num = 8;
				break;
			case 8:
				File.WriteAllLines("settings.ini", list);
				num = 9;
				break;
			}
		}
	}

	private void _FDD0(List<string> _FDD0, string _FDD1, string _FDD2)
	{
		_FDD0 obj = new _FDD0();
		int num = 0;
		int num2 = default(int);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				obj._FDD0 = _FDD1;
				num = 1;
				break;
			case 1:
				num2 = _FDD0.FindIndex(obj._FDD0);
				num = 2;
				break;
			case 2:
				if (num2 != -1)
				{
					_FDD0[num2] = obj._FDD0 + "=" + _FDD2;
					num = 3;
				}
				else
				{
					_FDD0.Add(obj._FDD0 + "=" + _FDD2);
					num = 4;
				}
				break;
			case 3:
				return;
			}
		}
	}

	private void _FDDB()
	{
		this._FDD0 = false;
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				_FDD1 = false;
				num = 1;
				break;
			case 1:
				_FDD2 = "";
				num = 2;
				break;
			case 2:
				this.m__FDD9 = false;
				num = 3;
				break;
			case 3:
				_FDD3 = false;
				num = 4;
				break;
			case 4:
				_FDD4 = "";
				num = 5;
				break;
			case 5:
				_FDD5 = 0;
				num = 6;
				break;
			case 6:
				_FDD6 = false;
				num = 7;
				break;
			case 7:
				_FDD7 = "";
				num = 8;
				break;
			case 8:
				_FDD8 = false;
				num = 9;
				break;
			}
		}
	}

	public bool _FDDC()
	{
		return this.m__FDD9;
	}
}
public class _FDE0 : Form
{
	private RichTextBox m__FDD0;

	private Panel m__FDD1;

	private Label m__FDD2;

	private Button m__FDD3;

	private Point _FDD4;

	private IContainer _FDD5;

	public _FDE0()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		if (true)
		{
		}
		((Form)this)._002Ector();
		((Control)this).Text = "Что нового?";
		((Form)this).Size = new Size(450, 550);
		((Control)this).BackColor = Color.FromArgb(15, 5, 30);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Control)this).DoubleBuffered = true;
		((Control)this).Paint += new PaintEventHandler(_FDD0);
		_FDD0();
		_FDD1();
	}

	private void _FDD0(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, Color.FromArgb(15, 5, 30), Color.FromArgb(40, 20, 60), 90f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD0()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0232: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected O, but got Unknown
		//IL_02f6: Expected O, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected O, but got Unknown
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected O, but got Unknown
		this.m__FDD1 = new Panel
		{
			Size = new Size(450, 60),
			Dock = (DockStyle)1
		};
		int num = 0;
		Button val = default(Button);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Control)this.m__FDD1).Paint += new PaintEventHandler(_FDD1);
				num = 1;
				break;
			case 1:
				this.m__FDD2 = new Label
				{
					Text = "Что нового?",
					Font = new Font("Arial", 18f, (FontStyle)1),
					ForeColor = Color.FromArgb(200, 100, 255),
					AutoSize = false,
					Size = new Size(450, 60),
					TextAlign = (ContentAlignment)32
				};
				num = 2;
				break;
			case 2:
				((Control)this.m__FDD1).Controls.Add((Control)(object)this.m__FDD2);
				num = 3;
				break;
			case 3:
				((Control)this).Controls.Add((Control)(object)this.m__FDD1);
				num = 4;
				break;
			case 4:
				this.m__FDD0 = new RichTextBox
				{
					Font = new Font("Calibri", 12f, (FontStyle)0),
					ForeColor = Color.FromArgb(200, 150, 255),
					BackColor = Color.FromArgb(40, 30, 70),
					BorderStyle = (BorderStyle)1,
					ReadOnly = true,
					Location = new Point(20, 80),
					Size = new Size(410, 390)
				};
				num = 5;
				break;
			case 5:
				((Control)this).Controls.Add((Control)(object)this.m__FDD0);
				num = 6;
				break;
			case 6:
				val = new Button
				{
					Text = "✕",
					Size = new Size(30, 30),
					Location = new Point(420, 0),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.Transparent,
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 12f)
				};
				num = 7;
				break;
			case 7:
				((ButtonBase)val).FlatAppearance.BorderSize = 0;
				num = 8;
				break;
			case 8:
				((Control)val).Click += _FDD0;
				num = 9;
				break;
			case 9:
				((Control)this).Controls.Add((Control)(object)val);
				num = 10;
				break;
			case 10:
				this.m__FDD3 = new Button
				{
					Text = "OK",
					Size = new Size(110, 40),
					Location = new Point(170, 490),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.FromArgb(100, 0, 200),
					ForeColor = Color.FromArgb(255, 230, 0),
					Font = new Font("Arial", 12f, (FontStyle)1)
				};
				num = 11;
				break;
			case 11:
				((ButtonBase)this.m__FDD3).FlatAppearance.BorderSize = 0;
				num = 12;
				break;
			case 12:
				((Control)this.m__FDD3).Click += _FDD1;
				num = 13;
				break;
			case 13:
				((Control)this).Controls.Add((Control)(object)this.m__FDD3);
				num = 14;
				break;
			case 14:
				((Control)this).MouseDown += new MouseEventHandler(_FDD0);
				num = 15;
				break;
			case 15:
				((Control)this).MouseMove += new MouseEventHandler(_FDD1);
				num = 16;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, MouseEventArgs _FDD1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		if ((int)_FDD1.Button == 1048576)
		{
			_FDD4 = _FDD1.Location;
		}
	}

	private void _FDD1(object _FDD0, MouseEventArgs _FDD1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (true)
		{
		}
		if ((int)_FDD1.Button == 1048576)
		{
			((Form)this).Location = new Point(((Form)this).Location.X - _FDD4.X + _FDD1.X, ((Form)this).Location.Y - _FDD4.Y + _FDD1.Y);
			((Control)this).Update();
		}
	}

	private void _FDD1()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		string text = "POSTMonitor.newupadete.txt";
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(text);
			if (stream == null)
			{
				MessageBox.Show("Ресурс '" + text + "' не найден.", "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
				return;
			}
			using StreamReader streamReader = new StreamReader(stream);
			string text2 = streamReader.ReadToEnd();
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 0:
					((Control)this.m__FDD0).Text = text2;
					num = 1;
					break;
				case 1:
					_FDD2();
					num = 2;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			for (int num2 = 0; num2 == 0; num2 = 1)
			{
				MessageBox.Show("Не удалось загрузить ресурс с обновлением: " + ex.Message, "Ошибка", (MessageBoxButtons)0, (MessageBoxIcon)16);
			}
		}
	}

	private void _FDD2()
	{
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		((TextBoxBase)this.m__FDD0).SelectAll();
		int num = 0;
		string text = default(string);
		int num4 = default(int);
		int num3 = default(int);
		Match match = default(Match);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDD0.SelectionColor = Color.FromArgb(200, 150, 255);
				num = 1;
				continue;
			case 1:
				text = ((Control)this.m__FDD0).Text;
				num = 2;
				continue;
			case 2:
				foreach (Match item in Regex.Matches(text, "(^|\\n)— .+?(?=(\\n— |\\z))", RegexOptions.Singleline))
				{
					int index = item.Index;
					int length = item.Length;
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num4 = text.IndexOf('\n', index);
							num2 = 1;
							continue;
						case 1:
							if (num4 == -1)
							{
								num4 = text.Length;
							}
							num3 = num4 - index;
							num2 = 2;
							continue;
						case 2:
							((TextBoxBase)this.m__FDD0).Select(index, num3);
							num2 = 3;
							continue;
						case 3:
							this.m__FDD0.SelectionColor = Color.FromArgb(0, 150, 255);
							num2 = 4;
							continue;
						case 4:
							this.m__FDD0.SelectionFont = new Font("Calibri", 12f, (FontStyle)1);
							num2 = 5;
							continue;
						case 5:
							if (length > num3)
							{
								((TextBoxBase)this.m__FDD0).Select(index + num3, length - num3);
								num2 = 6;
								continue;
							}
							break;
						case 6:
							this.m__FDD0.SelectionColor = Color.FromArgb(200, 150, 255);
							num2 = 7;
							continue;
						default:
							this.m__FDD0.SelectionFont = new Font("Calibri", 12f, (FontStyle)0);
							break;
						}
						break;
					}
				}
				match = Regex.Match(text, "^.+");
				num = 3;
				continue;
			case 3:
				if (match.Success)
				{
					((TextBoxBase)this.m__FDD0).Select(match.Index, match.Length);
					num = 4;
					continue;
				}
				break;
			case 4:
				this.m__FDD0.SelectionColor = Color.FromArgb(255, 230, 0);
				num = 5;
				continue;
			case 5:
				this.m__FDD0.SelectionFont = new Font("Calibri", 14f, (FontStyle)1);
				break;
			}
			((TextBoxBase)this.m__FDD0).SelectionLength = 0;
			num = 6;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (true)
		{
		}
		if (disposing && _FDD5 != null)
		{
			_FDD5.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void _FDD3()
	{
		_FDD5 = new Container();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
				num = 1;
				break;
			case 1:
				((Form)this).ClientSize = new Size(800, 450);
				num = 2;
				break;
			case 2:
				((Control)this).Text = "UpdateInfoForm";
				num = 3;
				break;
			}
		}
	}

	private void _FDD1(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (true)
		{
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this.m__FDD1).ClientRectangle, Color.FromArgb(60, 0, 100), Color.FromArgb(0, 80, 120), 45f);
		try
		{
			_FDD1.Graphics.FillRectangle((Brush)(object)val, ((Control)this.m__FDD1).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}
}
public class _FDE1 : Form
{
	private Timer m__FDD0;

	private Timer m__FDD1;

	private double m__FDD2;

	private bool m__FDD3;

	private Label m__FDD4;

	private Button _FDD5;

	public _FDE1(Form _FDD0)
	{
		if (true)
		{
		}
		this.m__FDD3 = true;
		((Form)this)._002Ector();
		this._FDD0(_FDD0);
		this._FDD0();
	}

	private void _FDD0(Form _FDD0)
	{
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected O, but got Unknown
		//IL_02ae: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		int num = 0;
		Point location = default(Point);
		int num2 = default(int);
		int num3 = default(int);
		Rectangle workingArea = default(Rectangle);
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				((Form)this).StartPosition = (FormStartPosition)0;
				num = 1;
				break;
			case 1:
				((Form)this).Size = new Size(250, 120);
				num = 2;
				break;
			case 2:
				((Control)this).BackColor = Color.Magenta;
				num = 3;
				break;
			case 3:
				((Form)this).TransparencyKey = Color.Magenta;
				num = 4;
				break;
			case 4:
				((Form)this).TopMost = true;
				num = 5;
				break;
			case 5:
				((Form)this).ShowInTaskbar = false;
				num = 6;
				break;
			case 6:
				((Control)this).DoubleBuffered = true;
				num = 7;
				break;
			case 7:
				if (_FDD0 != null)
				{
					location = _FDD0.Location;
					num = 8;
					break;
				}
				goto IL_0191;
			case 8:
				num2 = location.X + ((Control)_FDD0).Width + 10;
				num = 9;
				break;
			case 9:
				location = _FDD0.Location;
				num = 10;
				break;
			case 10:
				num3 = location.Y + 50;
				num = 11;
				break;
			case 11:
				workingArea = Screen.FromControl((Control)(object)_FDD0).WorkingArea;
				num = 12;
				break;
			case 12:
				if (num2 + ((Control)this).Width > workingArea.Right)
				{
					location = _FDD0.Location;
					num = 13;
					break;
				}
				goto IL_0161;
			case 13:
				num2 = location.X - ((Control)this).Width - 10;
				goto IL_0161;
			case 14:
				this.m__FDD4 = new Label
				{
					Text = "⚠\ufe0f РИСК БАНА 100%!\n\nНЕ СОВЕТУЮ ВКЛЮЧАТЬ!",
					Font = new Font("Arial", 10f, (FontStyle)1),
					ForeColor = Color.FromArgb(255, 220, 220),
					AutoSize = false,
					Size = new Size(210, 80),
					Location = new Point(15, 20),
					TextAlign = (ContentAlignment)32,
					BackColor = Color.Transparent
				};
				num = 15;
				break;
			case 15:
				_FDD5 = new Button
				{
					Text = "✕",
					Size = new Size(20, 20),
					Location = new Point(((Control)this).Width - 25, 5),
					FlatStyle = (FlatStyle)0,
					BackColor = Color.Transparent,
					ForeColor = Color.FromArgb(255, 150, 150),
					Font = new Font("Arial", 8f, (FontStyle)1)
				};
				num = 16;
				break;
			case 16:
				((ButtonBase)_FDD5).FlatAppearance.BorderSize = 0;
				num = 17;
				break;
			case 17:
				((Control)_FDD5).Click += _FDD1;
				num = 18;
				break;
			case 18:
				((Control)this).Controls.AddRange((Control[])(object)new Control[2]
				{
					(Control)this.m__FDD4,
					(Control)_FDD5
				});
				num = 19;
				break;
			case 19:
				((Control)this).Click += _FDD2;
				num = 20;
				break;
			case 20:
				{
					((Control)this.m__FDD4).Click += _FDD3;
					num = 21;
					break;
				}
				IL_0161:
				if (num3 + ((Control)this).Height > workingArea.Bottom)
				{
					num3 = workingArea.Bottom - ((Control)this).Height - 20;
				}
				((Form)this).Location = new Point(num2, num3);
				goto IL_0191;
				IL_0191:
				((Control)this).Paint += new PaintEventHandler(this._FDD0);
				num = 14;
				break;
			}
		}
	}

	private void _FDD0()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		this.m__FDD0 = new Timer();
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				this.m__FDD0.Interval = 15;
				num = 1;
				break;
			case 1:
				this.m__FDD0.Tick += _FDD0;
				num = 2;
				break;
			case 2:
				this.m__FDD1 = new Timer();
				num = 3;
				break;
			case 3:
				this.m__FDD1.Interval = 4000;
				num = 4;
				break;
			case 4:
				this.m__FDD1.Tick += _FDD4;
				num = 5;
				break;
			}
		}
	}

	private void _FDD0(object _FDD0, PaintEventArgs _FDD1)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		Graphics graphics = _FDD1.Graphics;
		for (int num = 0; num == 0; num = 1)
		{
			graphics.SmoothingMode = (SmoothingMode)4;
		}
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, Color.FromArgb(200, 50, 0, 0), Color.FromArgb(220, 80, 10, 20), 45f);
		try
		{
			graphics._FDD0((Brush)(object)val, new Rectangle(3, 3, ((Control)this).Width - 6, ((Control)this).Height - 6), 12);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Pen val2 = new Pen(Color.FromArgb(255, 180, 80, 80), 1.5f);
		try
		{
			graphics._FDD0(val2, new Rectangle(3, 3, ((Control)this).Width - 6, ((Control)this).Height - 6), 12);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		LinearGradientBrush val3 = new LinearGradientBrush(new Rectangle(5, 5, ((Control)this).Width - 10, 3), Color.FromArgb(120, 255, 120, 120), Color.Transparent, 90f);
		try
		{
			graphics._FDD0((Brush)(object)val3, new Rectangle(6, 6, ((Control)this).Width - 12, ((Control)this).Height - 12), 8);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	protected override void SetVisibleCore(bool value)
	{
		((Form)this).SetVisibleCore(value);
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (value)
				{
					((Form)this).Opacity = 0.0;
					num = 1;
					break;
				}
				return;
			case 1:
				this.m__FDD0.Start();
				num = 2;
				break;
			default:
				this.m__FDD1.Start();
				return;
			}
		}
	}

	private void _FDD0(object _FDD0, EventArgs _FDD1)
	{
		int num;
		if (this.m__FDD3)
		{
			this.m__FDD2 += 0.08;
			num = 0;
		}
		else
		{
			this.m__FDD2 -= 0.06;
			num = 3;
		}
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				if (this.m__FDD2 >= 0.92)
				{
					this.m__FDD2 = 0.92;
					num = 1;
					continue;
				}
				break;
			case 1:
				this.m__FDD0.Stop();
				num = 2;
				continue;
			case 3:
				if (this.m__FDD2 <= 0.0)
				{
					this.m__FDD2 = 0.0;
					num = 4;
					continue;
				}
				break;
			case 4:
				this.m__FDD0.Stop();
				num = 5;
				continue;
			case 5:
				((Control)this).Hide();
				num = 6;
				continue;
			case 6:
				((Component)this).Dispose();
				break;
			case 2:
				break;
			}
			((Form)this).Opacity = this.m__FDD2;
			num = 7;
		}
	}

	private void _FDD1()
	{
		this.m__FDD3 = false;
		for (int num = 0; num == 0; num = 1)
		{
			this.m__FDD0.Start();
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		Timer obj = this.m__FDD0;
		int num;
		if (obj == null)
		{
			num = 0;
			goto IL_000e;
		}
		obj.Stop();
		goto IL_002c;
		IL_0040:
		Timer obj2 = this.m__FDD0;
		if (obj2 == null)
		{
			num = 2;
			goto IL_000e;
		}
		((Component)(object)obj2).Dispose();
		goto IL_0054;
		IL_0068:
		((Form)this).OnFormClosing(e);
		num = 4;
		goto IL_000e;
		IL_000e:
		switch (num)
		{
		default:
			return;
		case 0:
			break;
		case 1:
			goto IL_0040;
		case 2:
			goto IL_0054;
		case 3:
			goto IL_0068;
		}
		goto IL_002c;
		IL_002c:
		Timer obj3 = this.m__FDD1;
		if (obj3 == null)
		{
			num = 1;
			goto IL_000e;
		}
		obj3.Stop();
		goto IL_0040;
		IL_0054:
		Timer obj4 = this.m__FDD1;
		if (obj4 == null)
		{
			num = 3;
			goto IL_000e;
		}
		((Component)(object)obj4).Dispose();
		goto IL_0068;
	}

	private void _FDD1(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}

	private void _FDD2(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}

	private void _FDD3(object _FDD0, EventArgs _FDD1)
	{
		((Form)this).Close();
	}

	private void _FDD4(object _FDD0, EventArgs _FDD1)
	{
		this.m__FDD1.Stop();
		for (int num = 0; num == 0; num = 1)
		{
			this._FDD1();
		}
	}
}
public static class _FDE2
{
	public static void _FDD0(this Graphics _FDD0, Brush _FDD1, Rectangle _FDD2, int _FDD3)
	{
		if (true)
		{
		}
		GraphicsPath val = _FDE2._FDD0(_FDD2, _FDD3);
		try
		{
			_FDD0.FillPath(_FDD1, val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void _FDD0(this Graphics _FDD0, Pen _FDD1, Rectangle _FDD2, int _FDD3)
	{
		if (true)
		{
		}
		GraphicsPath val = _FDE2._FDD0(_FDD2, _FDD3);
		try
		{
			_FDD0.DrawPath(_FDD1, val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static GraphicsPath _FDD0(Rectangle _FDD0, int _FDD1)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		int num = _FDD1 * 2;
		int num2 = 0;
		int num3 = default(int);
		Size size = default(Size);
		Rectangle rectangle = default(Rectangle);
		GraphicsPath val = default(GraphicsPath);
		while (true)
		{
			switch (num2)
			{
			case 0:
				num3 = _FDD1 * 2;
				num2 = 1;
				break;
			case 1:
				size = new Size(num, num3);
				num2 = 2;
				break;
			case 2:
				rectangle = new Rectangle(_FDD0.Location, size);
				num2 = 3;
				break;
			case 3:
				val = new GraphicsPath();
				num2 = 4;
				break;
			case 4:
				if (_FDD1 == 0)
				{
					val.AddRectangle(_FDD0);
					num2 = 5;
				}
				else
				{
					val.AddArc(rectangle, 180f, 90f);
					num2 = 6;
				}
				break;
			case 5:
				return val;
			case 6:
				rectangle.X = _FDD0.Right - num;
				num2 = 7;
				break;
			case 7:
				val.AddArc(rectangle, 270f, 90f);
				num2 = 8;
				break;
			case 8:
				rectangle.Y = _FDD0.Bottom - num3;
				num2 = 9;
				break;
			case 9:
				val.AddArc(rectangle, 0f, 90f);
				num2 = 10;
				break;
			case 10:
				rectangle.X = _FDD0.Left;
				num2 = 11;
				break;
			case 11:
				val.AddArc(rectangle, 90f, 90f);
				num2 = 12;
				break;
			case 12:
				val.CloseFigure();
				num2 = 13;
				break;
			default:
				return val;
			}
		}
	}
}
internal class _FDE3
{
	private static ResourceManager m__FDD0;

	private static CultureInfo m__FDD1;

	internal _FDE3()
	{
	}

	internal static ResourceManager _FDD0()
	{
		if (true)
		{
		}
		if (_FDE3.m__FDD0 == null)
		{
			_FDE3.m__FDD0 = new ResourceManager("POSTMonitor.Properties.Resources", typeof(_FDE3).Assembly);
		}
		return _FDE3.m__FDD0;
	}

	internal static CultureInfo _FDD1()
	{
		return _FDE3.m__FDD1;
	}

	internal static void _FDD0(CultureInfo _FDD0)
	{
		_FDE3.m__FDD1 = _FDD0;
	}

	internal static Bitmap _FDD2()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (true)
		{
		}
		return (Bitmap)_FDD0().GetObject("LoadingAnimation", _FDE3.m__FDD1);
	}

	internal static Bitmap _FDD3()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (true)
		{
		}
		return (Bitmap)_FDD0().GetObject("telegram_icon", _FDE3.m__FDD1);
	}
}
internal sealed class _FDE4 : ApplicationSettingsBase
{
	private static _FDE4 m__FDD0 = (_FDE4)(object)SettingsBase.Synchronized((SettingsBase)(object)new _FDE4());

	public static _FDE4 _FDD0()
	{
		return _FDE4.m__FDD0;
	}
}
