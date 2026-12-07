/*
 * alunos: João Gabriel da Silva e Gael Felix
 *
 * Enunciado:
 * Crie uma tela para cadastro de aluno de academia com os seguintes requisitos,
 * os seguintes campos são obrigatórios:
 * 1. Nome (String)
 * 2. Idade (int)
 * 3. Peso (float)
 * 4. Altura (float)
 * 5. Objetivo (String)
 * A tela deve conter os seguintes botões:
 * 1. Incluir (registra no banco de dados, sem consistência)
 * 2. Limpar
 * 3. Apresenta Dados
 * 4. Sair
 */

import java.awt.BorderLayout;
import java.awt.FlowLayout;
import java.awt.GridLayout;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;

import javax.swing.BorderFactory;
import javax.swing.JButton;
import javax.swing.JFrame;
import javax.swing.JLabel;
import javax.swing.JOptionPane;
import javax.swing.JPanel;
import javax.swing.JTextField;
import javax.swing.SwingUtilities;

public class CadastroAlunoAcademia extends JFrame {

    private static final String URL =
            "jdbc:sqlserver://localhost:14330;"
                    + "databaseName=aulajava;"
                    + "integratedSecurity=true;"
                    + "encrypt=true;"
                    + "trustServerCertificate=true;";

    private final JTextField txtNome = new JTextField();
    private final JTextField txtIdade = new JTextField();
    private final JTextField txtPeso = new JTextField();
    private final JTextField txtAltura = new JTextField();
    private final JTextField txtObjetivo = new JTextField();

    private final JButton btnIncluir = new JButton("Incluir");
    private final JButton btnLimpar = new JButton("Limpar");
    private final JButton btnApresentaDados = new JButton("Apresenta Dados");
    private final JButton btnSair = new JButton("Sair");

    public CadastroAlunoAcademia() {
        super("Cadastro de Aluno - Academia");
        setDefaultCloseOperation(EXIT_ON_CLOSE);
        setLayout(new BorderLayout());

        JPanel pnlCampos = new JPanel(new GridLayout(5, 2, 5, 8));
        pnlCampos.setBorder(BorderFactory.createEmptyBorder(15, 15, 5, 15));
        pnlCampos.add(new JLabel("Nome:"));
        pnlCampos.add(txtNome);
        pnlCampos.add(new JLabel("Idade:"));
        pnlCampos.add(txtIdade);
        pnlCampos.add(new JLabel("Peso (kg):"));
        pnlCampos.add(txtPeso);
        pnlCampos.add(new JLabel("Altura (m):"));
        pnlCampos.add(txtAltura);
        pnlCampos.add(new JLabel("Objetivo:"));
        pnlCampos.add(txtObjetivo);

        JPanel pnlBotoes = new JPanel(new FlowLayout(FlowLayout.CENTER, 8, 10));
        pnlBotoes.add(btnIncluir);
        pnlBotoes.add(btnLimpar);
        pnlBotoes.add(btnApresentaDados);
        pnlBotoes.add(btnSair);

        add(pnlCampos, BorderLayout.CENTER);
        add(pnlBotoes, BorderLayout.SOUTH);

        btnIncluir.addActionListener(e -> incluir());
        btnLimpar.addActionListener(e -> limpar());
        btnApresentaDados.addActionListener(e -> apresentaDados());
        btnSair.addActionListener(e -> System.exit(0));

        setSize(480, 270);
        setResizable(false);
        setLocationRelativeTo(null);
    }


    private void incluir() {

        String sql = "INSERT INTO tbalunos "
                + "(nome, idade, peso, altura, objetivo) "
                + "VALUES (?, ?, ?, ?, ?)";

        try (Connection con = DriverManager.getConnection(URL);
             PreparedStatement ps = con.prepareStatement(sql)) {

            ps.setString(1, txtNome.getText());
            ps.setInt(2, Integer.parseInt(
                    txtIdade.getText().trim()));

            ps.setFloat(3, lerFloat(txtPeso.getText()));
            ps.setFloat(4, lerFloat(txtAltura.getText()));

            ps.setString(5, txtObjetivo.getText());

            ps.executeUpdate();

            JOptionPane.showMessageDialog(
                    this, "Aluno incluído com sucesso!");

        } catch (Exception ex) {

            JOptionPane.showMessageDialog(
                    this,
                    "Erro ao incluir: " + ex.getMessage(),
                    "Erro",
                    JOptionPane.ERROR_MESSAGE);
        }
    }


    private void limpar() {
        txtNome.setText("");
        txtIdade.setText("");
        txtPeso.setText("");
        txtAltura.setText("");
        txtObjetivo.setText("");
        txtNome.requestFocus();
    }

    private void apresentaDados() {
        try {
            int idade = Integer.parseInt(txtIdade.getText().trim());
            float peso = lerFloat(txtPeso.getText());
            float altura = lerFloat(txtAltura.getText());

            String json = "{\n"
                    + "  \"nome\": \"" + escapar(txtNome.getText()) + "\",\n"
                    + "  \"idade\": " + idade + ",\n"
                    + "  \"peso\": " + peso + ",\n"
                    + "  \"altura\": " + altura + ",\n"
                    + "  \"objetivo\": \"" + escapar(txtObjetivo.getText()) + "\"\n"
                    + "}";

            JOptionPane.showMessageDialog(this, json, "Dados em JSON",
                    JOptionPane.INFORMATION_MESSAGE);
        } catch (NumberFormatException ex) {
            JOptionPane.showMessageDialog(this,
                    "Idade, peso e altura precisam ser numéricos.",
                    "Erro", JOptionPane.ERROR_MESSAGE);
        }
    }

    private float lerFloat(String texto) {
        return Float.parseFloat(texto.trim().replace(',', '.'));
    }

    private String escapar(String texto) {
        return texto.replace("\\", "\\\\")
                .replace("\"", "\\\"")
                .replace("\n", "\\n")
                .replace("\r", "\\r")
                .replace("\t", "\\t");
    }

    public static void main(String[] args) {
        SwingUtilities.invokeLater(() -> new CadastroAlunoAcademia().setVisible(true));
    }
}
